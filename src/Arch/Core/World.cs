using System.Buffers;
using System.Diagnostics.Contracts;
using System.Threading;
using Arch.Core.Extensions;
using Arch.Core.Extensions.Internal;
using Arch.Core.Utils;
using Collections.Pooled;
using CommunityToolkit.HighPerformance;
using Schedulers;
using Array = System.Array;

namespace Arch.Core;

/// <summary>
///     The <see cref="RecycledEntity"/> struct
///     stores information about a recycled <see cref="Entity"/>: its ID and its version.
/// </summary>
[SkipLocalsInit]
internal record struct RecycledEntity
{
    /// <summary>
    ///     The recycled id.
    /// </summary>
    public readonly int Id;

    /// <summary>
    ///     The new version.
    /// </summary>
    public readonly int Version;

    /// <summary>
    ///     Initializes a new instance of the <see cref="RecycledEntity"/> struct.
    /// </summary>
    /// <param name="id">Its ID.</param>
    /// <param name="version">Its version.</param>
    public RecycledEntity(int id, int version)
    {
        Id = id;
        Version = version;
    }
}

/// <summary>
///     The <see cref="IForEach"/> interface
///     provides a method to execute logic on an <see cref="Entity"/>.
/// </summary>
/// <remarks>
///     Commonly used with queries to provide a clean API.
/// </remarks>
public interface IForEach
{
    /// <summary>
    ///     Called on an <see cref="Entity"/> to execute logic on it.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>

    public void Update(Entity entity);
}

/// <summary>
///     The <see cref="ForEach"/> delegate
///     provides a callback to execute logic on an <see cref="Entity"/>.
/// </summary>
/// <param name="entity">The <see cref="Entity"/>.</param>
public delegate void ForEach(Entity entity);

// Static world, create and destroy
#region Static Create and Destroy
public partial class World
{
    /// <summary>
    ///     A list of all existing <see cref="Worlds"/>.
    ///     Should not be modified by the user.
    /// </summary>
    public static World[] Worlds
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _worlds;
    }

    private static World[] _worlds = new World[4];

    /// <summary>
    ///     Guards <see cref="_worlds"/>, <see cref="RecycledWorldIds"/> and world id assignment.
    ///     A dedicated lock object: locking the array itself is unsound because the array
    ///     reference is replaced on resize, after which concurrent creators lock different
    ///     objects and race — duplicate world ids and lost slot writes (NREs in
    ///     <see cref="EntityExtensions"/>, AccessViolation in <see cref="Chunk"/>).
    /// </summary>
    private static readonly object WorldsLock = new();

    /// <summary>
    ///     Stores recycled <see cref="World"/> IDs.
    /// </summary>
    private static PooledQueue<int> RecycledWorldIds {  get; set; } = new(8);

    /// <summary>
    ///     Tracks how many <see cref="World"/>s exists.
    /// </summary>
    public static int WorldSize => Interlocked.CompareExchange(ref worldSizeUnsafe, 0, 0);

    private static int worldSizeUnsafe;

    /// <summary>
    ///     The shared static <see cref="JobScheduler"/> used for Multithreading.
    /// </summary>
    public static JobScheduler? SharedJobScheduler { get; set; }

    private bool _isDisposed;

    /// <summary>
    ///     The base/minimum <see cref="Chunk"/> size in bytes of all <see cref="World"/>s that are created without passing one.
    ///     Set it once at startup, <see cref="World"/>s that already exist keep theirs.
    ///     Larger <see cref="Chunk"/>s iterate large <see cref="World"/>s faster, but every <see cref="Archetype"/> allocates at least one.
    /// </summary>
    public static int DefaultChunkSizeInBytes { get; set; } = 16_384;

    /// <summary>
    ///     The minimum amount of <see cref="Entity"/>s per <see cref="Chunk"/> of all <see cref="World"/>s that are created without passing one.
    ///     Set it once at startup, <see cref="World"/>s that already exist keep theirs.
    /// </summary>
    public static int DefaultMinimumAmountOfEntitiesPerChunk { get; set; } = 100;

    /// <summary>
    ///     Creates a <see cref="World"/> instance.
    /// </summary>
    /// <param name="chunkSizeInBytes">The base/minimum <see cref="Chunk"/> size in bytes, <see cref="DefaultChunkSizeInBytes"/> if null.</param>
    /// <param name="minimumAmountOfEntitiesPerChunk">The minimum amount of <see cref="Entity"/>s per <see cref="Chunk"/>, <see cref="DefaultMinimumAmountOfEntitiesPerChunk"/> if null.</param>
    /// <param name="archetypeCapacity">The initial <see cref="Archetypes"/> capacity.</param>
    /// <param name="entityCapacity">The initial <see cref="Entity"/> capacity.</param>
    /// <returns>The created <see cref="World"/> instance.</returns>
    public static World Create(int? chunkSizeInBytes = null, int? minimumAmountOfEntitiesPerChunk = null, int archetypeCapacity = 2, int entityCapacity = 64)
    {
        var chunkSize = chunkSizeInBytes ?? DefaultChunkSizeInBytes;
        var minimumEntitiesPerChunk = minimumAmountOfEntitiesPerChunk ?? DefaultMinimumAmountOfEntitiesPerChunk;

#if PURE_ECS
        return new World(-1, chunkSize, minimumEntitiesPerChunk, archetypeCapacity, entityCapacity);
#else
        lock (WorldsLock)
        {
            var recycle = RecycledWorldIds.TryDequeue(out var id);
            var recycledId = recycle ? id : WorldSize;

            var world = new World(recycledId, chunkSize, minimumEntitiesPerChunk, archetypeCapacity, entityCapacity);

            var worlds = _worlds;
            if (recycledId >= worlds.Length)
            {
                // Fill the slot in the copy before publishing the new array so readers
                // (EntityExtensions and generated accessors index Worlds without a lock,
                // and Entity handles carry an address dependency on the array reference)
                // never observe a published array whose contents are not yet visible on
                // weakly-ordered CPUs (ARM64).
                var resized = new World[worlds.Length * 2];
                Array.Copy(worlds, resized, worlds.Length);
                resized[recycledId] = world;
                Volatile.Write(ref _worlds, resized);
            }
            else
            {
                Volatile.Write(ref worlds[recycledId], world);
            }

            Interlocked.Increment(ref worldSizeUnsafe);
            return world;
        }
#endif
    }

    /// <summary>
    ///     Destroys an existing <see cref="World"/>.
    /// </summary>
    /// <param name="world">The <see cref="World"/> to destroy.</param>
    public static void Destroy(World world)
    {
        world.Dispose();
    }
}

#endregion

// Constructors, properties, disposal
#region World Management

/// <summary>
///     The <see cref="World"/> class
///     stores <see cref="Entity"/>s in <see cref="Archetype"/>s and <see cref="Chunk"/>s, manages them, and provides methods to query for specific <see cref="Entity"/>s.
/// </summary>
/// <remarks>
///     The <see cref="World"/> class is only thread-safe under specific circumstances. Read-only operations like querying entities can be done simultaneously by multiple threads.
///     However, any method which mentions "structural changes" must not run alongside any other methods. Any operation that adds or removes an <see cref="Entity"/>, or changes
///     its <see cref="Archetype"/> counts as a structural change. Structural change methods are also marked with <see cref="StructuralChangeAttribute"/>, to enable source-generators
///     to edit their behavior based on the thread-safety of the method.
/// </remarks>
public partial class World : IDisposable
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="World"/> class.
    /// </summary>
    /// <param name="id">Its unique ID.</param>
    /// <param name="baseChunkSize">The base/minimum <see cref="Chunk"/> size in bytes.</param>
    /// <param name="baseChunkEntityCount">The minimum amount of <see cref="Entity"/>s per <see cref="Chunk"/>.</param>
    /// <param name="archetypeCapacity">The initial capacity for <see cref="Archetypes"/>.</param>
    /// <param name="entityCapacity">The initial capacity for <see cref="Entity"/>s.</param>
    private World(int id, int baseChunkSize, int baseChunkEntityCount, int archetypeCapacity, int entityCapacity)
    {
        Id = id;

        // Mapping.
        GroupToArchetype = new Dictionary<int, Archetype>(archetypeCapacity);

        // Entity stuff.
        Archetypes = new Archetypes(archetypeCapacity);
        EntityInfo = new EntityInfoStorage(Archetypes, baseChunkSize, entityCapacity);
        RecycledIds = new Stack<RecycledEntity>(entityCapacity);

        // Query.
        QueryCache = new Dictionary<QueryDescription, Query>(archetypeCapacity);

        // Multithreading/Jobs.
        JobHandles = new NetStandardList<JobHandle>(Environment.ProcessorCount);

        // Config
        BaseChunkSize = baseChunkSize;
        BaseChunkEntityCount = baseChunkEntityCount;
    }

    /// <summary>
    ///     The unique <see cref="World"/> ID.
    /// </summary>
    public int Id {  get; }

    /// <summary>
    ///     The amount of <see cref="Entity"/>s currently stored by this <see cref="World"/>.
    /// </summary>
    public int Size {  get; internal set; }

    /// <summary>
    ///     The available <see cref="Entity"/> capacity of this <see cref="World"/>.
    /// </summary>
    public int Capacity {  get; internal set; }

    /// <summary>
    ///     All <see cref="Archetype"/>s that exist in this <see cref="World"/>.
    /// </summary>
    public Archetypes Archetypes {  get; }

    /// <summary>
    ///     Maps an <see cref="Entity"/> to its <see cref="EntityInfo"/> for quick lookup.
    /// </summary>
    internal EntityInfoStorage EntityInfo {  get; }

    /// <summary>
    ///     Stores recycled <see cref="Entity"/> IDs and their last version.
    ///     The most recently destroyed id is reused first, since its memory is the most likely to be still cached.
    /// </summary>
    internal Stack<RecycledEntity> RecycledIds {  get; set; }

    /// <summary>
    ///     The <see cref="Archetype"/> that <see cref="GetOrCreate"/> or <see cref="TryGetArchetype(in Signature, out Archetype)"/> found or created last, which saves the search when the next one has the same <see cref="Signature"/>.
    /// </summary>
    private Archetype? _lastFoundArchetype;

    /// <summary>
    ///     A cache to map <see cref="QueryDescription"/> to their <see cref="Core.Query"/>, to avoid allocs.
    /// </summary>
    internal Dictionary<QueryDescription, Query> QueryCache {  get; set; }

    /// <summary>
    ///     The <see cref="Chunk"/> size of each <see cref="Archetype"/> in bytes.
    /// <remarks>For the best cache optimisation use values that are divisible by 16Kb.</remarks>
    /// </summary>
    public int BaseChunkSize { get; private set; } = 16_384;

    /// <summary>
    ///     The minimum number of <see cref="Arch.Core.Entity"/>'s that should fit into a <see cref="Chunk"/> within all <see cref="Archetype"/>s.
    ///     On the basis of this, the <see cref="Archetypes"/>s chunk size may increase.
    /// </summary>
    public int BaseChunkEntityCount { get; private set; } = 100;

    /// <summary>
    ///     Returns the next <see cref="Entity"/>, either recycled from <see cref="RecycledIds"/> or newly created.
    /// <param name="entity">The next <see cref="Entity"/> which was either recycled from an <see cref="RecycledEntity"/> or newly created.</param>
    /// </summary>
    /// <remarks>Does not add it to the <see cref="EntityInfo"/> yet.</remarks>
    private void GetOrCreateEntityInternal(out Entity entity)
    {
        var recycle = RecycledIds.TryPop(out var recycledId);
        var recycled = recycle ? recycledId : new RecycledEntity(Size, 1);
        entity = new Entity(recycled.Id, Id, recycled.Version);
        Size++;
    }

    /// <summary>
    ///     Destroys/Recycles an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/> to destroy/recycle.</param>
    /// <remarks>Also removes it from the <see cref="EntityInfo"/>.</remarks>
    private void DestroyEntityInternal(Entity entity)
    {
        var recycledEntity = new RecycledEntity(entity.Id, unchecked(entity.Version + 1));
        RecycledIds.Push(recycledEntity);
        EntityInfo.Remove(entity.Id);
        Size--;
    }

    /// <summary>
    ///     Creates a new <see cref="Entity"/> using its given component structure/<see cref="Archetype"/>.
    ///     Might resize its target <see cref="Archetype"/> and allocate new space if its full.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="types">Its component structure/<see cref="Archetype"/>.</param>
    /// <returns></returns>
    [StructuralChange]
    public Entity Create(params ComponentType[] types)
    {
        return Create((Signature)types);
    }

    // TODO: Find cleaner way to resize the EntityInfo? Let archetype.Create return an amount which is added to Capacity or whatever?
    /// <summary>
    ///     Creates a new <see cref="Entity"/> using its given component structure/<see cref="Archetype"/>.
    ///     Might resize its target <see cref="Archetype"/> and allocate new space if its full.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="types">Its component structure/<see cref="Archetype"/>.</param>
    /// <returns></returns>
    [StructuralChange]
    public Entity Create(in Signature types)
    {
        // Create new entity and put it to the back of the array
        GetOrCreateEntityInternal(out var entity);

        // Add to archetype & mapping
        var archetype = GetOrCreate(in types);
        var allocatedEntities = archetype.Add(entity, out var slot);

        // Resize map & Array to fit all potential new entities
        Capacity += allocatedEntities;
        EntityInfo.EnsureCapacity(Capacity);

        // Add entity to info storage
        EntityInfo.Add(entity.Id, archetype, slot, entity.Version);
        OnEntityCreated(entity);

#if EVENTS
        foreach (ref var type in types)
        {
            OnComponentAdded(entity, type);
        }
#endif

        return entity;
    }

    /// <summary>
    ///     Moves an <see cref="Entity"/> from one <see cref="Archetype"/> <see cref="Slot"/> to another.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="data">The <see cref="EntityData"/> of the supplied entity.</param>
    /// <param name="source">Its <see cref="Archetype"/>.</param>
    /// <param name="destination">The new <see cref="Archetype"/>.</param>
    /// <param name="destinationSlot">The new <see cref="Slot"/> in which the moved <see cref="Entity"/> will land.</param>
    /// <param name="transition">The cached <see cref="ArchetypeTransition"/> from source to destination, if there is one.</param>
    internal void Move(Entity entity, ref EntityData data, Archetype source, Archetype destination, out Slot destinationSlot, ArchetypeTransition? transition = null)
    {
        // Entity should match the supplied EntityData.
        Debug.Assert(entity == source.Entity(ref data.Slot));

        // A common mistake, happening in many cases.
        Debug.Assert(source != destination, "From-Archetype is the same as the To-Archetype. Entities cannot move within the same archetype using this function. Probably an attempt was made to attach already existing components to the entity or to remove non-existing ones.");

        // Copy entity to other archetype
        var slot = data.Slot;
        var allocatedEntities = destination.Add(entity, out destinationSlot);
        if (transition is null)
        {
            Archetype.CopyComponents(source, ref slot, destination, ref destinationSlot);
        }
        else
        {
            Archetype.CopyComponents(source, ref slot, transition, ref destinationSlot);
        }

        source.Remove(slot, out var movedEntity);

        // Update moved entity from the remove
        EntityInfo.Move(movedEntity, slot);

        data.ArchetypeId = destination.Id;
        data.Slot = destinationSlot;

        // Calculate the entity difference between the moved archetypes to allocate more space accordingly.
        Capacity += allocatedEntities;
        EntityInfo.EnsureCapacity(Capacity);
    }

    /// <summary>
    ///     Destroys an <see cref="Entity"/>.
    ///     Might resize its target <see cref="Archetype"/> and release memory.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    [StructuralChange]
    public void Destroy(Entity entity)
    {
        #if EVENTS
        // Raise the OnComponentRemoved event for each component on the entity.
        var arch = GetArchetype(entity);
        foreach (var compType in arch.Signature)
        {
            OnComponentRemoved(entity, compType);
        }
        #endif

        OnEntityDestroyed(entity);

        // Remove from archetype and move other entity to replace its slot
        ref var entityData = ref EntityInfo.GetEntityData(entity.Id);
        Archetypes.GetById(entityData.ArchetypeId).Remove(entityData.Slot, out var movedEntityId);
        EntityInfo.Move(movedEntityId, entityData.Slot);

        DestroyEntityInternal(entity);
    }

    /// <summary>
    ///     Creates a <see cref="Core.Query"/> using a <see cref="QueryDescription"/>
    ///     which can be used to iterate over the matching <see cref="Entity"/>s, <see cref="Archetype"/>s and <see cref="Chunk"/>s.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which components are searched for.</param>
    /// <returns>The generated <see cref="Core.Query"/></returns>
    [MethodImpl(MethodImplOptions.NoInlining)]
    [Pure]
    public Query Query(in QueryDescription queryDescription)
    {
        var queryCache = QueryCache; // Store locally to only access the field once

        #if NET6_0_OR_GREATER
        ref var queryRef = ref CollectionsMarshal.GetValueRefOrAddDefault(queryCache, queryDescription, out bool exists);
        if (exists)
        {
            return queryRef!;
        }
        else
        {
            var newQuery = new Query(Archetypes, queryDescription);
            queryRef = newQuery;
            return newQuery;
        }
        #else
        if (queryCache.TryGetValue(queryDescription, out var query))
        {
            return query;
        }

        query = new Query(Archetypes, queryDescription);
        queryCache.Add(queryDescription, query);
        return query;
        #endif
    }

    /// <summary>
    ///     Counts all <see cref="Entity"/>s that match a <see cref="QueryDescription"/> and returns the number.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies the components or <see cref="Entity"/>s for which to search.</param>
    [Pure]
    public int CountEntities(in QueryDescription queryDescription)
    {
        var counter = 0;
        var query = Query(in queryDescription);
        foreach (var archetype in query.GetArchetypeIterator())
        {
            var entities = archetype.EntityCount;
            counter += entities;
        }

        return counter;
    }

    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s and puts them into the given <see cref="Span{T}"/>.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies the components or <see cref="Entity"/>s for which to search.</param>
    /// <param name="list">The <see cref="Span{T}"/> receiving the found <see cref="Entity"/>s.</param>
    /// <param name="start">The start index inside the <see cref="Span{T}"/>. Default is 0.</param>
    public void GetEntities(in QueryDescription queryDescription, Span<Entity> list, int start = 0)
    {
        var index = 0;
        var query = Query(in queryDescription);
        foreach (ref var chunk in query)
        {
            ref var entityFirstElement = ref chunk.Entity(0);
            foreach (var entityIndex in chunk)
            {
                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                list[start + index] = entity;
                index++;
            }
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Archetype"/>s and puts them into the given <see cref="IList{T}"/>.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies the components for which to search.</param>
    /// <param name="archetypes">The <see cref="Span{T}"/> receiving <see cref="Archetype"/>s containing <see cref="Entity"/>s with the matching components.</param>
    /// <param name="start">The start index inside the <see cref="Span{T}"/>. Default is 0.</param>
    public void GetArchetypes(in QueryDescription queryDescription, Span<Archetype> archetypes, int start = 0)
    {
        var index = 0;
        var query = Query(in queryDescription);
        foreach (var archetype in query.GetArchetypeIterator())
        {
            archetypes[start + index] = archetype;
            index++;
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Chunk"/>s and put them into the given <see cref="IList{T}"/>.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which components are searched for.</param>
    /// <param name="chunks">The <see cref="Span{T}"/> receiving <see cref="Chunk"/>s containing <see cref="Entity"/>s with the matching components.</param>
    /// <param name="start">The start index inside the <see cref="Span{T}"/>. Default is 0.</param>
    public void GetChunks(in QueryDescription queryDescription, Span<Chunk> chunks, int start = 0)
    {
        var index = 0;
        var query = Query(in queryDescription);
        foreach (ref var chunk in query)
        {
            chunks[start + index] = chunk;
            index++;
        }
    }

    /// <summary>
    ///     Creates and returns a new <see cref="Enumerator{T}"/> instance to iterate over all <see cref="Archetype"/>s.
    /// </summary>
    /// <returns>A new <see cref="Enumerator{T}"/> instance.</returns>
    [Pure]
    public Enumerator<Archetype> GetEnumerator()
    {
        return new Enumerator<Archetype>(Archetypes.AsSpan());
    }


    /// <summary>
    ///     Clears or resets this <see cref="World"/> instance. Will drop used <see cref="Archetypes"/> and therefore release some memory to the garbage collector.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    [StructuralChange]
    public void Clear()
    {
        Capacity = 0;
        Size = 0;

        // Clear
        _lastFoundArchetype = null;
        RecycledIds.Clear();
        JobHandles.Clear();
        GroupToArchetype.Clear();
        EntityInfo.Clear();
        QueryCache.Clear();
        Archetypes.Clear();
    }

    /// <summary>
    ///     Disposes this <see cref="World"/> instance and removes it from the static <see cref="Worlds"/> list.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    [StructuralChange]
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    ///     Implementation of the dispose pattern.
    /// </summary>
    /// <param name="disposing"></param>
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
        {
            return;
        }

        _isDisposed = true;
        var world = this;
#if !PURE_ECS
        lock (WorldsLock)
        {
            Volatile.Write(ref _worlds[world.Id], null!);
            RecycledWorldIds.Enqueue(world.Id);
            Interlocked.Decrement(ref worldSizeUnsafe);
        }
#endif

        world.Capacity = 0;
        world.Size = 0;

        // Dispose
        world.JobHandles.Clear();
        world.GroupToArchetype.Clear();
        world.RecycledIds.Clear();
        world.QueryCache.Clear();
        world.Archetypes.Clear();
    }

    // It fails the WorldRecycle test.
    //~World()
    //{
    //    Dispose(false);
    //}

    /// <summary>
    ///     Converts this <see cref="World"/> to a human-readable <c>string</c>.
    /// </summary>
    /// <returns>A <c>string</c>.</returns>
    [Pure]
    public override string ToString()
    {
        return $"{GetType().Name} {{ {nameof(Id)} = {Id}, {nameof(Capacity)} = {Capacity}, {nameof(Size)} = {Size} }}";
    }
}

#endregion

// Archetype management of the world
#region Archetypes

public partial class World
{
    /// <summary>
    ///     Maps a <see cref="Components"/> hash to its <see cref="Archetype"/>.
    /// </summary>
    internal Dictionary<int, Archetype> GroupToArchetype {  get; set; }

        /// <summary>
    ///     Ensures the capacity of a specific <see cref="Archetype"/> determined by the <see cref="Signature"/>.
    /// </summary>
    /// <param name="signature">The <see cref="Signature"/>.</param>
    /// <param name="amount">The amount of <see cref="Entity"/>s that should fit in there.</param>
    /// <returns>The <see cref="Archetype"/> where the capacity was ensured.</returns>
    public Archetype EnsureCapacity(in Signature signature, int amount)
    {
        // Ensure size of archetype
        var archetype = GetOrCreate(signature);
        Capacity -= archetype.EntityCapacity;     // Reduce capacity, in case the previous capacity was already included, ensures more and more till memory leak
        archetype.EnsureEntityCapacity(archetype.EntityCount + amount);

        // Ensure size of world
        var requiredCapacity = Capacity + archetype.EntityCapacity;
        EntityInfo.EnsureCapacity(requiredCapacity);
        Capacity = requiredCapacity;

        return archetype;
    }

    /// <summary>
    ///     Ensures the capacity of a specific <see cref="Archetype"/> determined by the <see cref="Signature"/>.
    /// </summary>
    /// <param name="amount">The amount of <see cref="Entity"/>s that should fit in there.</param>
    /// <returns>The <see cref="Archetype"/> where the capacity was ensured.</returns>
    public Archetype EnsureCapacity<T>(int amount)
    {
        return EnsureCapacity(in Component<T>.Signature, amount);
    }

        /// <summary>
    ///     Returns an <see cref="Archetype"/> based on its components. If it does not exist, it will be created.
    /// </summary>
    /// <param name="signature">Its <see cref="ComponentType"/>s.</param>
    /// <returns>An existing or new <see cref="Archetype"/>.</returns>
    internal Archetype GetOrCreate(in Signature signature)
    {
        if (TryGetArchetype(signature, out var archetype))
        {
            return archetype;
        }

        // Create archetype
        archetype = new Archetype(signature, BaseChunkSize, BaseChunkEntityCount);
        _lastFoundArchetype = archetype;

        AddToHashGroup(signature.GetHashCode(), archetype);
        Archetypes.Add(archetype);

        // Archetypes always allocate one single chunk upon construction
        Capacity += archetype.EntitiesPerChunk;
        EntityInfo.EnsureCapacity(Capacity);

        return archetype;
    }

    /// <summary>
    ///     Tries to find an <see cref="Archetype"/> by its hash, then by its exact bits among those sharing the hash.
    /// </summary>
    /// <param name="hash">Its hash.</param>
    /// <param name="bits">Its component bits.</param>
    /// <param name="archetype">The found <see cref="Archetype"/>.</param>
    /// <returns>True if found, otherwise false.</returns>
    [Pure]
    private bool TryGetArchetype(int hash, Span<uint> bits, [MaybeNullWhen(false)] out Archetype archetype)
    {
        GroupToArchetype.TryGetValue(hash, out var candidate);
        while (candidate != null)
        {
            if (BitSet.SameBits(candidate.BitSet.AsSpan(), bits))
            {
                archetype = candidate;
                return true;
            }

            candidate = candidate.NextWithSameHash;
        }

        archetype = null;
        return false;
    }

    /// <summary>
    ///     Tries to find an <see cref="Archetype"/> by its component bits.
    /// </summary>
    /// <param name="spanBitSet">Its component bits.</param>
    /// <param name="archetype">The found <see cref="Archetype"/>.</param>
    /// <returns>True if found, otherwise false.</returns>
    [Pure]
    internal bool TryGetArchetype(SpanBitSet spanBitSet, [MaybeNullWhen(false)] out Archetype archetype)
    {
        return TryGetArchetype(spanBitSet.GetHashCode(), spanBitSet.AsSpan(), out archetype);
    }

    /// <summary>
    ///     Tries to find an <see cref="Archetype"/> by a provided <see cref="Signature"/>.
    /// </summary>
    /// <param name="signature">Its <see cref="Signature"/>.</param>
    /// <param name="archetype">The found <see cref="Archetype"/>.</param>
    /// <returns>True if found, otherwise false.</returns>
    public bool TryGetArchetype(in Signature signature, [MaybeNullWhen(false)] out Archetype archetype)
    {
        // Creating many entities of the same structure asks for the same archetype again and again.
        var last = _lastFoundArchetype;
        if (last is not null && ReferenceEquals(last.Signature.ComponentsArray, signature.ComponentsArray))
        {
            archetype = last;
            return true;
        }

        GroupToArchetype.TryGetValue(signature.GetHashCode(), out var candidate);
        while (candidate != null)
        {
            if (candidate.Signature.Equals(signature))
            {
                _lastFoundArchetype = candidate;
                archetype = candidate;
                return true;
            }

            candidate = candidate.NextWithSameHash;
        }

        archetype = null;
        return false;
    }

    /// <summary>
    ///     Registers an <see cref="Archetype"/> under its hash, keeping others with the same hash reachable.
    /// </summary>
    /// <param name="hash">The hash of its <see cref="Signature"/>.</param>
    /// <param name="archetype">The <see cref="Archetype"/>.</param>
    internal void AddToHashGroup(int hash, Archetype archetype)
    {
        GroupToArchetype.TryGetValue(hash, out var head);
        archetype.NextWithSameHash = head;
        GroupToArchetype[hash] = archetype;
    }

    /// <summary>
    ///     Unregisters an <see cref="Archetype"/> from its hash, keeping others with the same hash reachable.
    /// </summary>
    /// <param name="hash">The hash of its <see cref="Signature"/>.</param>
    /// <param name="archetype">The <see cref="Archetype"/>.</param>
    private void RemoveFromHashGroup(int hash, Archetype archetype)
    {
        if (!GroupToArchetype.TryGetValue(hash, out var current))
        {
            return;
        }

        if (current == archetype)
        {
            if (archetype.NextWithSameHash is { } next)
            {
                GroupToArchetype[hash] = next;
            }
            else
            {
                GroupToArchetype.Remove(hash);
            }
        }
        else
        {
            while (current.NextWithSameHash is { } next && next != archetype)
            {
                current = next;
            }

            if (current.NextWithSameHash == archetype)
            {
                current.NextWithSameHash = archetype.NextWithSameHash;
            }
        }

        archetype.NextWithSameHash = null;
    }

    /// <summary>
    ///     Destroys the passed <see cref="Archetype"/> and removes it from this <see cref="World"/>.
    /// </summary>
    /// <param name="archetype">The <see cref="Archetype"/> to destroy.</param>
    internal void DestroyArchetype(Archetype archetype)
    {
        var hash = Component.GetHashCode(archetype.Signature);
        _lastFoundArchetype = null;
        Archetypes.Remove(archetype);
        RemoveFromHashGroup(hash, archetype);

        // Remove archetype from the transitions of other archetypes.
        foreach (var otherArchetype in this)
        {
            otherArchetype.RemoveTransitionsTo(archetype);
        }

        archetype.Clear();
        Capacity -= archetype.EntitiesPerChunk;
    }

    /// <summary>
    ///     Trims this <see cref="World"/> instance and releases unused memory.
    ///     Should not be called every single update or frame.
    ///     One single <see cref="Chunk"/> from each <see cref="Archetype"/> is spared.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    [StructuralChange]
    public void TrimExcess()
    {
        Capacity = 0;

        // Trim entity info and archetypes
        EntityInfo.TrimExcess();
        for (var index = Archetypes.Count - 1; index >= 0; index--)
        {
            // Remove empty archetypes.
            var archetype = Archetypes[index];
            if (archetype.EntityCount == 0)
            {
                Capacity += archetype.EntitiesPerChunk; // Since the destruction substracts that amount, add it before due to the way we calculate the new capacity.
                DestroyArchetype(archetype);
                continue;
            }

            archetype.TrimExcess();
            Capacity += archetype.EntityCapacity;
        }

        // Keep every recycled id, since a new id comes from Size and a dropped one would reuse a live id
        EntityInfo.EnsureCapacity(Size + RecycledIds.Count);
    }
}

#endregion

// Queries
#region Queries

public partial class World
{
    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s by a <see cref="QueryDescription"/> and calls the passed <see cref="ForEach"/>.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which <see cref="Entity"/>s are searched for.</param>
    /// <param name="forEntity">The <see cref="ForEach"/> delegate.</param>
    public void Query(in QueryDescription queryDescription, ForEach forEntity)
    {
        Query(Query(in queryDescription), forEntity);
    }

    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s of a <see cref="Core.Query"/> and calls the passed <see cref="ForEach"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies which <see cref="Entity"/>s are searched for.</param>
    /// <param name="forEntity">The <see cref="ForEach"/> delegate.</param>
    public void Query(Query query, ForEach forEntity)
    {
        foreach (ref var chunk in query)
        {
            ref var entityLastElement = ref chunk.Entity(0);
            foreach (var entityIndex in chunk)
            {
                var entity = Unsafe.Add(ref entityLastElement, entityIndex);
                forEntity(entity);
            }
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s by a <see cref="QueryDescription"/> and calls the <see cref="IForEach"/> struct.
    ///     Inlines the call and is therefore faster than normal queries.
    /// </summary>
    /// <typeparam name="T">A struct implementation of the <see cref="IForEach"/> interface which is called on each <see cref="Entity"/> found.</typeparam>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    public void InlineQuery<T>(in QueryDescription queryDescription) where T : struct, IForEach
    {
        InlineQuery<T>(Query(in queryDescription));
    }

    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s of a <see cref="Core.Query"/> and calls the <see cref="IForEach"/> struct.
    ///     Inlines the call and skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <typeparam name="T">A struct implementation of the <see cref="IForEach"/> interface which is called on each <see cref="Entity"/> found.</typeparam>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    public void InlineQuery<T>(Query query) where T : struct, IForEach
    {
        var t = new T();

        foreach (ref var chunk in query)
        {
            ref var entityFirstElement = ref chunk.Entity(0);
            foreach (var entityIndex in chunk)
            {
                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                t.Update(entity);
            }
        }
    }

    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s by a <see cref="QueryDescription"/> and calls the passed <see cref="IForEach"/> struct.
    ///     Inlines the call and is therefore faster than normal queries.
    /// </summary>
    /// <typeparam name="T">A struct implementation of the <see cref="IForEach"/> interface which is called on each <see cref="Entity"/> found.</typeparam>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    public void InlineQuery<T>(in QueryDescription queryDescription, ref T iForEach) where T : struct, IForEach
    {
        InlineQuery(Query(in queryDescription), ref iForEach);
    }

    /// <summary>
    ///     Searches all matching <see cref="Entity"/>s of a <see cref="Core.Query"/> and calls the passed <see cref="IForEach"/> struct.
    ///     Inlines the call and skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <typeparam name="T">A struct implementation of the <see cref="IForEach"/> interface which is called on each <see cref="Entity"/> found.</typeparam>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    public void InlineQuery<T>(Query query, ref T iForEach) where T : struct, IForEach
    {
        foreach (ref var chunk in query)
        {
            ref var entityFirstElement = ref chunk.Entity(0);
            foreach (var entityIndex in chunk)
            {
                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                iForEach.Update(entity);
            }
        }
    }
}

#endregion

// Batch query operations
#region Batch Query Operations

public partial class World
{
    /// <summary>
    ///     An efficient method to destroy all <see cref="Entity"/>s matching a <see cref="QueryDescription"/>.
    ///     No <see cref="Entity"/>s are recopied which is much faster.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which <see cref="Entity"/>s will be destroyed.</param>
    [StructuralChange]
    public void Destroy(in QueryDescription queryDescription)
    {
        var query = Query(in queryDescription);
        foreach (var archetype in query.GetArchetypeIterator())
        {
            // Size -= archetype.EntityCount; Commented since DestroyEntity already does Size--
            foreach (ref var chunk in archetype)
            {
                ref var entityFirstElement = ref chunk.Entity(0);
                foreach (var index in chunk)
                {
                    var entity = Unsafe.Add(ref entityFirstElement, index);

                    #if EVENTS
                    // Raise the OnComponentRemoved event for each component on the entity.
                    var arch = GetArchetype(entity);
                    foreach (var compType in arch.Signature)
                    {
                        OnComponentRemoved(entity, compType);
                    }
                    #endif

                    OnEntityDestroyed(entity);
                    DestroyEntityInternal(entity);
                }
            }

            archetype.Clear();
        }
    }

    /// <summary>
    ///     An efficient method to set one component for all <see cref="Entity"/>s matching a <see cref="QueryDescription"/>.
    ///     No <see cref="Entity"/> lookups which makes it as fast as a inline query.
    /// </summary>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which <see cref="Entity"/>s will be targeted.</param>
    /// <param name="value">The value of the component to set.</param>
    public void Set<T>(in QueryDescription queryDescription, in T? value = default)
    {
        var query = Query(in queryDescription);
        foreach (ref var chunk in query)
        {
            ref var componentFirstElement = ref chunk.GetFirst<T>();
            foreach (var index in chunk)
            {
                ref var component = ref Unsafe.Add(ref componentFirstElement, index);
                component = value;
#if EVENTS
                ref var entity = ref chunk.Entity(index);
                OnComponentSet<T>(entity);
#endif
            }
        }
    }

    /// <summary>
    ///     An efficient method to add one component to all <see cref="Entity"/>s matching a <see cref="QueryDescription"/>.
    ///     No <see cref="Entity"/>s are recopied which is much faster.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which <see cref="Entity"/>s will be targeted.</param>
    /// <param name="component">The value of the component to add.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void Add<T>(in QueryDescription queryDescription, in T? component = default)
    {
        // BitSet to stack/span bitset, size big enough to contain ALL registered components.
        Span<uint> stack = stackalloc uint[BitSet.RequiredLength(ComponentRegistry.Size)];

        var query = Query(in queryDescription);
        foreach (var archetype in query.GetArchetypeIterator())
        {
            // Archetype with T shouldnt be skipped to prevent undefined behaviour.
            if (archetype.EntityCount == 0 || archetype.Has<T>())
            {
                continue;
            }

            // Create local bitset on the stack and set bits to get a new fitting bitset of the new archetype.
            archetype.BitSet.AsSpan(stack);
            var spanBitSet = new SpanBitSet(stack);
            spanBitSet.SetBit(Component<T>.ComponentType.Id);

            // Get or create new archetype.
            if (!TryGetArchetype(spanBitSet, out var newArchetype))
            {
                var newSignature = Signature.Add(archetype.Signature, Component<T>.Signature);
                newArchetype = GetOrCreate(newSignature);
            }

            // Get last slots before copy, for updating entityinfo later
            var archetypeSlot = archetype.CurrentSlot;
            var newArchetypeLastSlot = newArchetype.CurrentSlot;
            Slot.Shift(ref newArchetypeLastSlot, newArchetype.EntitiesPerChunk);
            EntityInfo.Shift(archetype, archetypeSlot, newArchetype, newArchetypeLastSlot);

            // Copy, Set and clear
            var oldCapacity = newArchetype.EntityCapacity;
            Archetype.Copy(archetype, newArchetype);
            var lastSlot = newArchetype.CurrentSlot;
            newArchetype.SetRange(in lastSlot, in newArchetypeLastSlot, in component);
            archetype.Clear();

            // Adjust capacity since the new archetype may have changed in size
            Capacity += newArchetype.EntityCapacity - oldCapacity;
            OnComponentAdded<T>(newArchetype);
        }

        EntityInfo.EnsureCapacity(Capacity);
    }

    /// <summary>
    ///     An efficient method to remove one component from <see cref="Entity"/>s matching a <see cref="QueryDescription"/>.
    ///     No <see cref="Entity"/>s are recopied which is much faster.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="queryDescription">The <see cref="QueryDescription"/> which specifies which <see cref="Entity"/>s will be targeted.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void Remove<T>(in QueryDescription queryDescription)
    {
        // BitSet to stack/span bitset, size big enough to contain ALL registered components.
        Span<uint> stack = stackalloc uint[BitSet.RequiredLength(ComponentRegistry.Size)];

        var query = Query(in queryDescription);
        foreach (var archetype in query.GetArchetypeIterator())
        {
            // Archetype without T shouldnt be skipped to prevent undefined behaviour.
            if (archetype.EntityCount <= 0 || !archetype.Has<T>())
            {
                continue;
            }

            // Create local bitset on the stack and set bits to get a new fitting bitset of the new archetype.
            var bitSet = archetype.BitSet;
            var spanBitSet = new SpanBitSet(bitSet.AsSpan(stack));
            spanBitSet.ClearBit(Component<T>.ComponentType.Id);

            // Get or create new archetype.
            if (!TryGetArchetype(spanBitSet, out var newArchetype))
            {
                var newSignature = Signature.Remove(archetype.Signature, Component<T>.Signature);
                newArchetype = GetOrCreate(newSignature);
            }

            OnComponentRemoved<T>(archetype);

            // Get last slots before copy, for updating entityinfo later
            var archetypeSlot = archetype.CurrentSlot;
            var newArchetypeLastSlot = newArchetype.CurrentSlot;
            Slot.Shift(ref newArchetypeLastSlot, newArchetype.EntitiesPerChunk);
            EntityInfo.Shift(archetype, archetypeSlot, newArchetype, newArchetypeLastSlot);

            // Copy and track capacity difference
            var oldCapacity = newArchetype.EntityCapacity;
            Archetype.Copy(archetype, newArchetype);
            archetype.Clear();

            // Adjust capacity since the new archetype may have changed in size
            Capacity += newArchetype.EntityCapacity - oldCapacity;
        }

        EntityInfo.EnsureCapacity(Capacity);
    }
}

#endregion

// Set, get and has
#region Accessors

public partial class World
{
    /// <summary>
    ///     Creates <see cref="Entity"/>s in an <see cref="Archetype"/> in a single pass, from their ids over their <see cref="Slot"/>s to their <see cref="EntityData"/>.
    ///     The capacity of the <see cref="Archetype"/> and the <see cref="EntityInfo"/> must have been ensured before.
    /// </summary>
    /// <param name="archetype">The <see cref="Archetype"/>.</param>
    /// <param name="amount">The amount of <see cref="Entity"/>s to create.</param>
    /// <param name="entities">The <see cref="Span{T}"/> where the created <see cref="Entity"/>s will be written to, empty if they are not needed.</param>
    /// <param name="first">The <see cref="Slot"/> of the first created <see cref="Entity"/>.</param>
    /// <param name="last">The <see cref="Slot"/> of the last created <see cref="Entity"/>, directly before <paramref name="first"/> if nothing is created.</param>
    internal void GetOrCreateEntitiesInternal(Archetype archetype, int amount, Span<Entity> entities, out Slot first, out Slot last)
    {
        // The first new entity lands behind the current slot, the last one is the current slot afterwards.
        first = archetype.CurrentSlot;
        first++;
        first.Wrap(archetype.EntitiesPerChunk);

        for (var index = 0; index < amount; index++)
        {
            GetOrCreateEntityInternal(out var entity);
            archetype.Add(entity, out var slot);
            EntityInfo.Add(entity.Id, archetype, slot, entity.Version);

            if (!entities.IsEmpty)
            {
                entities[index] = entity;
            }
        }

        last = archetype.CurrentSlot;
    }

    // TODO: Add entity creation event
    /// <summary>
    ///     Creates a set of <see cref="Entity"/>s of a certain <see cref="Signature"/> with default values and writes them into a desired <see cref="createdEntities"/>.
    /// </summary>
    /// <param name="createdEntities">An <see cref="Span{T}"/> with enough capacity to write all created <see cref="Entity"/>s into.</param>
    /// <param name="signature">The <see cref="Signature"/> each created entity will have.</param>
    /// <param name="amount">The amount of <see cref="Entity"/>s to create.</param>
    [StructuralChange]
    public void Create(Span<Entity> createdEntities, in Signature signature, int amount)
    {
        var archetype = EnsureCapacity(in signature, amount);
        GetOrCreateEntitiesInternal(archetype, amount, createdEntities, out _, out _);
    }

    /// <summary>
    ///     Creates a set of <see cref="Entity"/> with the desired structure and components.
    /// </summary>
    /// <param name="amount">The amount of <see cref="Entity"/>s to create.</param>
    /// <param name="cmp">The component.</param>
    /// <typeparam name="T">The component type.</typeparam>
    [StructuralChange]
    public void Create<T>(int amount, in T? cmp = default)
    {
        var archetype = EnsureCapacity<T>(amount);
        GetOrCreateEntitiesInternal(archetype, amount, default, out var firstSlot, out var lastSlot);
        archetype.SetRange(in lastSlot, in firstSlot, cmp);
    }

    /// <summary>
    ///     Sets or replaces a component for an <see cref="Entity"/>.
    /// </summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="component">The instance, optional.</param>
    public void Set<T>(Entity entity, in T? component = default)
    {
        ref var entityData = ref EntityInfo.GetEntityData(entity.Id);
        Archetypes.GetById(entityData.ArchetypeId).Set(ref entityData.Slot, in component);
        OnComponentSet<T>(entity);
    }

    /// <summary>
    ///     Checks if an <see cref="Entity"/> has a certain component.
    /// </summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>True if it has the desired component, otherwise false.</returns>
    [Pure]
    public bool Has<T>(Entity entity)
    {
        var archetype = EntityInfo.GetArchetype(entity.Id);
        return archetype.Has<T>();
    }

    /// <summary>
    ///     Returns a reference to the <typeparamref name="T"/> component of an <see cref="Entity"/>.
    /// </summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>A reference to the <typeparamref name="T"/> component.</returns>
    [Pure]
    public ref T Get<T>(Entity entity)
    {
        ref var entityData = ref EntityInfo.GetEntityData(entity.Id);
        return ref Archetypes.GetById(entityData.ArchetypeId).Get<T>(ref entityData.Slot);
    }

    /// <summary>
    ///     Tries to return a reference to the component of an <see cref="Entity"/>.
    ///     Will copy the component if its a struct.
    /// </summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="component">The found component.</param>
    /// <returns>True if it exists, otherwise false.</returns>
    [Pure]
    public bool TryGet<T>(Entity entity, out T? component)
    {
        ref var slot = ref EntityInfo.GetEntityData(entity.Id);
        if (!Archetypes.GetById(slot.ArchetypeId).TryIndex<T>(out int compIndex))
        {
            component = default;
            return false;
        }

        ref var chunk = ref Archetypes.GetById(slot.ArchetypeId).GetChunk(slot.Slot.ChunkIndex);
        Debug.Assert(compIndex != -1 && compIndex < chunk.Components.Length, $"Index is out of bounds, component {typeof(T)} with id {compIndex} does not exist in this archetype.");

        var array = Unsafe.As<T[]>(chunk.Components.DangerousGetReferenceAt(compIndex));
        component = array[slot.Slot.Index];
        return true;
    }

    /// <summary>
    ///     Tries to return a reference to the component of an <see cref="Entity"/>.
    /// </summary>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="exists">True if it exists, otherwise false.</param>
    /// <returns>A reference to the component.</returns>
    [Pure]
    public ref T TryGetRef<T>(Entity entity, out bool exists)
    {
        ref var slot = ref EntityInfo.GetEntityData(entity.Id);

        if (!Archetypes.GetById(slot.ArchetypeId).TryIndex<T>(out int compIndex))
        {
            exists = false;
            return ref Unsafe.NullRef<T>();
        }

        exists = true;
        ref var chunk = ref Archetypes.GetById(slot.ArchetypeId).GetChunk(slot.Slot.ChunkIndex);
        Debug.Assert(compIndex != -1 && compIndex < chunk.Components.Length, $"Index is out of bounds, component {typeof(T)} with id {compIndex} does not exist in this archetype.");

        var array = Unsafe.As<T[]>(chunk.Components.DangerousGetReferenceAt(compIndex));
        return ref array[slot.Slot.Index];
    }

    /// <summary>
    ///     Ensures the existence of an component on an <see cref="Entity"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="component">The component value used if its being added.</param>
    /// <returns>A reference to the component.</returns>
    [StructuralChange]
    public ref T AddOrGet<T>(Entity entity, T? component = default)
    {
        ref T cmp = ref TryGetRef<T>(entity, out var exists);
        if (exists)
        {
            return ref cmp;
        }

        Add(entity, component);
        return ref Get<T>(entity);
    }

    /// <summary>
    ///     Adds a new component to the <see cref="Entity"/> and moves it to the new <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="newArchetype">The <see cref="Entity"/>'s new <see cref="Archetype"/>.</param>
    /// <param name="slot">The new <see cref="Slot"/> in which the moved <see cref="Entity"/> will land.</param>
    /// <typeparam name="T">The component type.</typeparam>
    [SkipLocalsInit]
    [StructuralChange]
    internal void Add<T>(Entity entity, out Archetype newArchetype, out Slot slot)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];
        var oldArchetype = Archetypes.GetById(data.ArchetypeId);
        var type = Component<T>.ComponentType;
        var transition = GetOrCreateAddTransition(in type, oldArchetype);
        newArchetype = transition.Target;

        Move(entity, ref data, oldArchetype, newArchetype, out slot, transition);
    }

    /// <summary>
    ///     Adds a new component to the <see cref="Entity"/> and moves it to the new <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <typeparam name="T">The component type.</typeparam>
    [SkipLocalsInit]
    [StructuralChange]
    public void Add<T>(Entity entity)
    {
        Add<T>(entity, out _, out _);
        OnComponentAdded<T>(entity);
    }

    /// <summary>
    ///     Adds a new component to the <see cref="Entity"/> and moves it to the new <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="component">The component instance.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void Add<T>(Entity entity, in T component)
    {
        Add<T>(entity, out var newArchetype, out var slot);
        newArchetype.Set(ref slot, component);
        OnComponentAdded<T>(entity);
    }

    /// <summary>
    ///     Removes an component from an <see cref="Entity"/> and moves it to a different <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <typeparam name="T">The component type.</typeparam>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void Remove<T>(Entity entity)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];
        var oldArchetype = Archetypes.GetById(data.ArchetypeId);

        var type = Component<T>.ComponentType;
        var transition = GetOrCreateRemoveTransition(in type, oldArchetype);

        OnComponentRemoved<T>(entity);
        Move(entity, ref data, oldArchetype, transition.Target, out _, transition);
    }
}

#endregion

// Set & Get & Has non generic
#region Non-Generic Accessors

public partial class World
{

    /// <summary>
    ///     Sets or replaces a component for an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="component">The component.</param>

    public void Set(Entity entity, object component)
    {
        var entitySlot = EntityInfo.GetEntityData(entity.Id);
        Archetypes.GetById(entitySlot.ArchetypeId).Set(ref entitySlot.Slot, component);
        OnComponentSet(entity, (ComponentType)component.GetType());
    }

    /// <summary>
    ///     Sets or replaces a <see cref="Span{T}"/> of components for an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="components">The <see cref="Span{T}"/> of components.</param>

    public void SetRange(Entity entity, Span<object> components)
    {
        var entitySlot = EntityInfo.GetEntityData(entity.Id);
        foreach (var cmp in components)
        {
            Archetypes.GetById(entitySlot.ArchetypeId).Set(ref entitySlot.Slot, cmp);
            OnComponentSet(entity, (ComponentType)cmp.GetType());
        }
    }

    /// <summary>
    ///     Checks if an <see cref="Entity"/> has a certain component.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="type">The component <see cref="ComponentType"/>.</param>
    /// <returns>True if it has the desired component, otherwise false.</returns>

    [Pure]
    public bool Has(Entity entity, ComponentType type)
    {
        var archetype = EntityInfo.GetArchetype(entity.Id);
        return archetype.Has(type);
    }

    /// <summary>
    ///     Checks if an <see cref="Entity"/> has a certain component.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="types">The component <see cref="ComponentType"/>.</param>
    /// <returns>True if it has the desired component, otherwise false.</returns>

    [Pure]
    public bool HasRange(Entity entity, Span<ComponentType> types)
    {
        var archetype = EntityInfo.GetArchetype(entity.Id);
        foreach (var type in types)
        {
            if (!archetype.Has(type))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    ///     Returns a reference to the component of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="type">The component <see cref="ComponentType"/>.</param>
    /// <returns>A reference to the component.</returns>

    [Pure]
    public object? Get(Entity entity, ComponentType type)
    {
        var entitySlot = EntityInfo.GetEntityData(entity.Id);
        return Archetypes.GetById(entitySlot.ArchetypeId).Get(ref entitySlot.Slot, type);
    }

    /// <summary>
    ///     Returns an array of components of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="types">The component <see cref="ComponentType"/> as a <see cref="Span{T}"/>.</param>
    /// <returns>A reference to the component.</returns>

    [Pure]
    public object?[] GetRange(Entity entity, Span<ComponentType> types)
    {
        var entitySlot = EntityInfo.GetEntityData(entity.Id);
        var array = new object?[types.Length];
        for (var index = 0; index < types.Length; index++)
        {
            var type = types[index];
            array[index] = Archetypes.GetById(entitySlot.ArchetypeId).Get(ref entitySlot.Slot, type);
        }

        return array;
    }

    /// <summary>
    ///     Outputs the components of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="types">The component <see cref="ComponentType"/>.</param>
    /// <param name="components">A <see cref="Span{T}"/> in which the components are put.</param>

    public void GetRange(Entity entity, Span<ComponentType> types, Span<object?> components)
    {
        var entitySlot = EntityInfo.GetEntityData(entity.Id);
        for (var index = 0; index < types.Length; index++)
        {
            var type = types[index];
            components[index] = Archetypes.GetById(entitySlot.ArchetypeId).Get(ref entitySlot.Slot, type);
        }
    }

    /// <summary>
    ///     Tries to return a reference to the component of an <see cref="Entity"/>.
    ///     Will copy the component if its a struct.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="type">The component <see cref="ComponentType"/>.</param>
    /// <param name="component">The found component.</param>
    /// <returns>True if it exists, otherwise false.</returns>

    [Pure]
    public bool TryGet(Entity entity, ComponentType type, out object? component)
    {
        var slot = EntityInfo.GetEntityData(entity.Id);

        if (!Archetypes.GetById(slot.ArchetypeId).TryIndex(type, out int compIndex))
        {
            component = default;
            return false;
        }

        ref var chunk = ref Archetypes.GetById(slot.ArchetypeId).GetChunk(slot.Slot.ChunkIndex);
        Debug.Assert(compIndex != -1 && compIndex < chunk.Components.Length, $"Index is out of bounds, component {type} with id {compIndex} does not exist in this archetype.");
        component = chunk.GetBoxed(compIndex, slot.Slot.Index);
        return true;
    }

    /// <summary>
    ///     Adds a new component to the <see cref="Entity"/> and moves it to the new <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="cmp">The component.</param>
    [SkipLocalsInit]

    [StructuralChange]
    public void Add(Entity entity, in object cmp)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];

        var oldArchetype = Archetypes.GetById(data.ArchetypeId);
        var type = (ComponentType)cmp.GetType();
        var transition = GetOrCreateAddTransition(in type, oldArchetype);
        var newArchetype = transition.Target;

        Move(entity, ref data, oldArchetype, newArchetype, out var slot, transition);
        newArchetype.Set(ref slot, cmp);
        OnComponentAdded(entity, type);
    }

    /// <summary>
    ///     Adds a <see cref="IList{T}"/> of new components to the <see cref="Entity"/> and moves it to the new <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="components">The <see cref="Span{T}"/> of components.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void AddRange(Entity entity, Span<object> components)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];
        var oldArchetype = Archetypes.GetById(data.ArchetypeId);

        // BitSet to stack/span bitset, size big enough to contain ALL registered components.
        Span<uint> stack = stackalloc uint[BitSet.RequiredLength(ComponentRegistry.Size)];
        oldArchetype.BitSet.AsSpan(stack);

        // Create a span bitset, doing it local saves us headache and gargabe
        var spanBitSet = new SpanBitSet(stack);
        for (var index = 0; index < components.Length; index++)
        {
            var type = Component.GetComponentType(components[index].GetType());
            spanBitSet.SetBit(type.Id);
        }

        // Get existing or new archetype
        if (!TryGetArchetype(spanBitSet, out var newArchetype))
        {
            var newComponents = new ComponentType[components.Length];
            for (var index = 0; index < components.Length; index++)
            {
                newComponents[index] = (ComponentType)components[index].GetType();
            }

            var newSignature = Signature.Add(oldArchetype.Signature, newComponents);
            newArchetype = GetOrCreate(newSignature);
        }

        // Move and fire events
        Move(entity, ref data, oldArchetype, newArchetype, out var slot);
        foreach (var cmp in components)
        {
            newArchetype.Set(ref slot, cmp);
            OnComponentAdded(entity, cmp.GetType());
        }
    }

    /// <summary>
    ///     Adds an list of new components to the <see cref="Entity"/> and moves it to the new <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="world">The <see cref="World"/>.</param>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="components">A <see cref="Span{T}"/> of <see cref="ComponentType"/>'s, those are added to the <see cref="Entity"/>.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void AddRange(Entity entity, Span<ComponentType> components)
    {
        AddRangeWithoutEvents(entity, components);

#if EVENTS
        for (var i = 0; i < components.Length; i++)
        {
            OnComponentAdded(entity, components[i]);
        }
#endif
    }

    /// <summary>
    ///     Moves an <see cref="Entity"/> to the <see cref="Archetype"/> with several additional components, without firing events.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="components">A <see cref="Span{T}"/> of <see cref="ComponentType"/>'s, those are added to the <see cref="Entity"/>.</param>
    internal void AddRangeWithoutEvents(Entity entity, Span<ComponentType> components)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];
        var oldArchetype = Archetypes.GetById(data.ArchetypeId);

        var transition = GetOrCreateAddTransition(components, oldArchetype);
        Move(entity, ref data, oldArchetype, transition.Target, out _, transition);
    }

    /// <summary>
    ///     Removes a <see cref="ComponentType"/> from the <see cref="Entity"/> and moves it to a different <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="type">The <see cref="ComponentType"/> to remove from the <see cref="Entity"/>.</param>
    [StructuralChange]
    public void Remove(Entity entity, ComponentType type)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];
        var oldArchetype = Archetypes.GetById(data.ArchetypeId);
        var transition = GetOrCreateRemoveTransition(in type, oldArchetype);

        OnComponentRemoved(entity, type);
        Move(entity, ref data, oldArchetype, transition.Target, out _, transition);
    }

    /// <summary>
    ///     Removes a list of <see cref="ComponentType"/>s from the <see cref="Entity"/> and moves it to a different <see cref="Archetype"/>.
    /// </summary>
    /// <remarks>
    ///     Causes a structural change.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="types">A <see cref="Span{T}"/> of <see cref="ComponentType"/>s, that are removed from the <see cref="Entity"/>.</param>
    [SkipLocalsInit]
    [StructuralChange]
    public void RemoveRange(Entity entity, Span<ComponentType> types)
    {
        ref var data = ref EntityInfo.EntityData[entity.Id];
        var oldArchetype = Archetypes.GetById(data.ArchetypeId);

        var transition = GetOrCreateRemoveTransition(types, oldArchetype);

        // Fire events and move
        foreach (var type in types)
        {
            OnComponentRemoved(entity, type);
        }

        Move(entity, ref data, oldArchetype, transition.Target, out _, transition);
    }
}

#endregion

// Utility methods
#region Utility

public partial class World
{

    /// <summary>
    ///     Checks if the <see cref="Entity"/> is alive in this <see cref="World"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>True if it exists and is alive, otherwise false.</returns>
    [Pure]
    public bool IsAlive(Entity entity)
    {
        if (entity.Version <= 0)
        {
            return false;
        }

        ref var entityData = ref EntityInfo.TryGetEntityData(entity.Id, out var entityDataExists);
        return entityDataExists && entityData.Version == entity.Version;
    }

    /// <summary>
    ///     Checks if the <see cref="Entity"/> is alive in this <see cref="World"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <param name="exists"></param>
    /// <returns>Its <see cref="EntityData"/>.</returns>
    [Pure]
    public ref EntityData IsAlive(Entity entity, out bool exists)
    {
        if (entity.Version <= 0)
        {
            exists = false;
            return ref Unsafe.NullRef<EntityData>();
        }

        ref var entityData = ref EntityInfo.TryGetEntityData(entity.Id, out var entityDataExists);
        exists = entityDataExists && entityData.Version == entity.Version;
        return ref entityData;
    }

    /// <summary>
    ///     Returns the <see cref="EntityData"/> of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>The <see cref="EntityData"/> associated with that <see cref="Entity"/>.</returns>
    [Pure]
    public ref EntityData GetEntityData(Entity entity)
    {
        return ref EntityInfo.GetEntityData(entity.Id);
    }

    /// <summary>
    ///     Returns the <see cref="Archetype"/> of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>Its <see cref="Archetype"/>.</returns>
    [Pure]
    public Archetype GetArchetype(Entity entity)
    {
        return EntityInfo.GetArchetype(entity.Id);
    }

    /// <summary>
    ///     Returns the <see cref="Chunk"/> of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>A reference to its <see cref="Chunk"/>.</returns>
    [Pure]
    public ref readonly Chunk GetChunk(Entity entity)
    {
        var entityInfo = EntityInfo.GetEntityData(entity.Id);
        return ref Archetypes.GetById(entityInfo.ArchetypeId).GetChunk(entityInfo.Slot.ChunkIndex);
    }

    /// <summary>
    ///     Returns all <see cref="ComponentType"/>s of an <see cref="Entity"/>.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>Its array of <see cref="ComponentType"/>s.</returns>
    [Pure]
    public Signature GetSignature(Entity entity)
    {
        var archetype = EntityInfo.GetArchetype(entity.Id);
        return archetype.Signature;
    }

    /// <summary>
    ///     Returns all components of an <see cref="Entity"/> as an array.
    ///     Will allocate memory.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>A newly allocated array containing the entities components.</returns>
    [Pure]
    public object?[] GetAllComponents(Entity entity)
    {
        // Get archetype and chunk.
        var entitySlot = EntityInfo.GetEntityData(entity.Id);
        var archetype = Archetypes.GetById(entitySlot.ArchetypeId);
        ref var chunk = ref archetype.GetChunk(entitySlot.Slot.ChunkIndex);
        var components = chunk.Components;

        // Loop over components, collect and returns them.
        var entityIndex = entitySlot.Slot.Index;
        var cmps = new object?[components.Length];

        for (var index = 0; index < components.Length; index++)
        {
            cmps[index] = chunk.GetBoxed(index, entityIndex);
        }

        return cmps;
    }
}

public partial class World
{
    /// <summary>
    /// Creates a deep copy of the world, copying archetypes and chunks.
    /// </summary>
    /// <returns>A newly created World with all data copied from the original.</returns>
    public World Copy()
    {
        var copy = Create();

        // Keep the recycled ids in the same order, since a new id comes from Size and would otherwise reuse the id of a copied entity
        var recycledIds = RecycledIds.ToArray();
        for (var index = recycledIds.Length - 1; index >= 0; index--)
        {
            copy.RecycledIds.Push(recycledIds[index]);
        }

        copy.EntityInfo.EnsureCapacity(Size + RecycledIds.Count);

        var archetypes = Archetypes.Items;
        for (var index= 0; index < archetypes.Count; index++)
        {
            var archetype = archetypes[index];
            if (archetype.EntityCount <= 0)
            {
                continue;
            }

            var newArchetype = copy.GetOrCreate(archetype.Signature);
            var oldCapacity = newArchetype.EntityCapacity;
            Archetype.Copy(archetype, newArchetype, false);
            copy.Size += newArchetype.EntityCount;

            // Adjust capacity since the new archetype may have changed in size, Create relies on it to resize EntityInfo
            copy.Capacity += newArchetype.EntityCapacity - oldCapacity;

            // Register the copied entities, so the copy finds them by their Entity
            for (var chunkIndex = 0; chunkIndex <= newArchetype.Count; chunkIndex++)
            {
                ref var chunk = ref newArchetype.GetChunk(chunkIndex);
                for (var entityIndex = 0; entityIndex < chunk.Count; entityIndex++)
                {
                    var entity = chunk.Entity(entityIndex);
                    copy.EntityInfo.Add(entity.Id, newArchetype, new Slot(entityIndex, chunkIndex), entity.Version);
                }
            }
        }

        return copy;
    }
}

#endregion
