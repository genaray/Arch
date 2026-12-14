using System.Text;
using Arch.Core;
using Arch.Core.Extensions;
using Arch.Core.Extensions.Dangerous;
using Arch.Core.Utils;
using CommunityToolkit.HighPerformance;
using static NUnit.Framework.Assert;

namespace Arch.Tests;

/// <summary>
///     The <see cref="WorldTest"/> class
///     tests basic <see cref="World"/> operations.
/// </summary>
[TestFixture]
public sealed partial class WorldTest
{
    private World _world;

    private readonly ComponentType[] _entityGroup = [typeof(Transform), typeof(Rotation)];
    private readonly ComponentType[] _entityAiGroup = [typeof(Transform), typeof(Rotation), typeof(Ai)];

    [SetUp]
    public void Setup()
    {
        _world = World.Create();

        for (var index = 0; index < 10000; index++)
        {
            _world.Create(_entityGroup);
        }

        for (var index = 0; index < 10000; index++)
        {
            _world.Create(_entityAiGroup);
        }
    }

    [TearDown]
    public void Teardown()
    {
        World.Destroy(_world);
    }

    [Test]
    public void CreateUsesDefaultChunkSizeUnlessOneIsPassed()
    {
        var defaultChunkSize = World.DefaultChunkSizeInBytes;
        var defaultMinimumEntities = World.DefaultMinimumAmountOfEntitiesPerChunk;
        try
        {
            World.DefaultChunkSizeInBytes = 65_536;
            World.DefaultMinimumAmountOfEntitiesPerChunk = 7;

            using var defaultWorld = World.Create();
            using var explicitWorld = World.Create(chunkSizeInBytes: 4_096);

            That(defaultWorld.BaseChunkSize, Is.EqualTo(65_536));
            That(defaultWorld.BaseChunkEntityCount, Is.EqualTo(7));
            That(explicitWorld.BaseChunkSize, Is.EqualTo(4_096));
            That(explicitWorld.BaseChunkEntityCount, Is.EqualTo(7));
        }
        finally
        {
            World.DefaultChunkSizeInBytes = defaultChunkSize;
            World.DefaultMinimumAmountOfEntitiesPerChunk = defaultMinimumEntities;
        }
    }

    [Test]
    public void TryGetArchetypeFindsArchetypeByBitSetInLargerBuffer()
    {
        var archetype = _world.GetArchetype(_world.Create(_entityGroup));

        Span<uint> padded = stackalloc uint[BitSet.RequiredLength(ComponentRegistry.Size) + 8];
        archetype.BitSet.AsSpan(padded);

        That(_world.TryGetArchetype(new SpanBitSet(padded), out var found), Is.True);
        That(found, Is.SameAs(archetype));
    }

    [Test]
    public void TryGetArchetypeFindsSameArchetypeRepeatedlyAndByEqualSignature()
    {
        var signature = new Signature(typeof(Transform), typeof(Ai));
        var archetype = _world.GetArchetype(_world.Create(in signature));

        That(_world.TryGetArchetype(in signature, out var first), Is.True);
        That(_world.TryGetArchetype(in signature, out var second), Is.True);
        That(_world.TryGetArchetype(new Signature(typeof(Transform), typeof(Ai)), out var equal), Is.True);

        That(first, Is.SameAs(archetype));
        That(second, Is.SameAs(archetype));
        That(equal, Is.SameAs(archetype));
    }

    [Test]
    public void TryGetArchetypeDoesNotReturnCachedArchetypeAfterClear()
    {
        var signature = new Signature(typeof(Transform), typeof(Ai));
        _world.Create(in signature);
        That(_world.TryGetArchetype(in signature, out _), Is.True);

        _world.Clear();

        That(_world.TryGetArchetype(in signature, out _), Is.False);
    }

    [Test]
    public void CreateSingleComponentBatchOnFreshWorld()
    {
        using var world = World.Create();

        world.Create(10, 42);

        That(world.Size, Is.EqualTo(10));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> is being recycled correctly.
    /// </summary>
    [Test]
    public void WorldRecycle()
    {
        // Recycled ids are handed out FIFO, so drain the queue left behind by earlier
        // world-churning tests to make the reuse check below deterministic. The queue can
        // never hold more ids than the id space allocated so far, which Worlds.Length bounds.
        var drained = new World[World.Worlds.Length];
        for (var index = 0; index < drained.Length; index++)
        {
            drained[index] = World.Create();
        }

        try
        {
            var firstWorld = World.Create();
            World.Destroy(firstWorld);

            var secondWorld = World.Create();
            That(secondWorld.Id, Is.EqualTo(firstWorld.Id));
            World.Destroy(secondWorld);
        }
        finally
        {
            foreach (var world in drained)
            {
                World.Destroy(world);
            }
        }
    }

    /// <summary>
    ///     Check the dispose pattern.
    /// </summary>
    [Test]
    public void WorldDestroyTwice()
    {
        using var worldA = World.Create(); // World A has ID 0 and size 0
        worldA.Create(); // worldA is now size 1
        World.Destroy(worldA); // world A is size 0

        using var worldB = World.Create(); // World B has ID 0 and size 0
        var e0 = worldB.Create(0); // world B now has size 1
        World.Destroy(worldA); // World B still appears to have size 1
        var e1 = worldB.Create(0); // World B has size 2

        worldB.Get<int>(e0); // This causes a null reference exception
        worldB.Get<int>(e1); // This also causes a null reference exception
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> creates <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void Create()
    {
        using var world = World.Create();

        var size = world.Size;
        var entity = world.Create(_entityGroup);

        That(entity.Id, Is.EqualTo(0));
        That(world.Size, Is.EqualTo(size + 1));
        That(world.Capacity, Is.EqualTo(world.Archetypes[0].EntityCapacity));
        That(entity.Version, Is.EqualTo(1));
        True(world.IsAlive(entity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> creates <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void CreateAll()
    {
        var size = 1024;
        using var world = World.Create();

        var transform = new Transform { X = size, Y = size };
        var rotation = new Rotation{ X = size, Y = size, W = size, Z = size};
        world.Create(size, transform , rotation);

        var queryDesc = new QueryDescription().WithAll<Transform, Rotation>();
        world.Query(queryDesc, (Entity entity, ref Transform entityTransform, ref Rotation entityRotation) =>
        {
            That(world.IsAlive(entity));
            That(entity.Version, Is.EqualTo(1));
            That(world.HasRange(entity, _entityGroup));

            That(world.Get<Transform>(entity).X, Is.EqualTo(size));
            That(world.Get<Rotation>(entity).X, Is.EqualTo(size));
            That(entityTransform.X, Is.EqualTo(size));
            That(entityRotation.X, Is.EqualTo(size));
        });

        That(world.Size, Is.EqualTo(size));
        That(world.Capacity, Is.EqualTo(world.Archetypes[0].EntityCapacity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> creates <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void CreateAll_By_Signature()
    {
        var size = 1024;
        using var world = World.Create();

        // Bulk create entities
        var createdEntities = (Span<Entity>)stackalloc Entity[size];
        world.Create(createdEntities, _entityGroup, size);

        // Check if they are correctly setup
        var index = 0;
        foreach (var entity in createdEntities)
        {
            That(entity.Id, Is.EqualTo(index));
            That(world.IsAlive(entity));
            That(entity.Version, Is.EqualTo(1));
            That(world.HasRange(entity, _entityGroup));
            index++;
        }

        That(world.Size, Is.EqualTo(size));
        That(world.Capacity, Is.EqualTo(world.Archetypes[0].EntityCapacity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> destroys <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void Destroy()
    {
        var worldSizeBefore = _world.Size;
        var entity = _world.Create(_entityGroup);
        var worldSizeAfter = _world.Size;
        _world.Destroy(entity);

        That(_world.Size, Is.EqualTo(worldSizeBefore));
        Less(worldSizeBefore, worldSizeAfter);
        False(_world.IsAlive(entity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> is capable of destroying all <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void DestroyAll()
    {
        var query = new QueryDescription(all: [typeof(Transform)]);

        var entities = new Entity[_world.CountEntities(query)];
        _world.GetEntities(query, entities.AsSpan());

        for (var i = 0; i < entities.Length; i++)
        {
            var entity = entities[i];
            _world.Destroy(entity);
        }

        That(_world.Size, Is.EqualTo(0));
        That(_world.Archetypes[0].Count, Is.EqualTo(0));
        That(_world.Archetypes[1].Count, Is.EqualTo(0));
    }

    /// <summary>
    ///     Tests an edge case where entities are being bulk moved between archetypes and destroyed at the same time.
    /// </summary>
    [Test]
    public void DestroyEdgeCase()
    {

        using var world = World.Create();

        var entitiesToChangeColor = new QueryDescription().WithAll<Transform>();
        var entities = new List<Entity>();
        for (var i = 0; i < 10_000; i++)
        {
            var ent = world.Create(_entityGroup);
            entities.Add(ent);
        }

        for (var i = 8; i < entities.Count; i++)
        {
            var ent = entities[i];
            if (i % 3 != 0)
            {
                continue;
            }

            // A demonstration of bulk adding and removing components.
            world.Add(in entitiesToChangeColor, 1);
            world.Remove<int>(in entitiesToChangeColor);

            world.Destroy(ent);
        }
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> recycles destroyed <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void Recycle()
    {
        using var localWorld = World.Create();

        // Destroy & create new entity to see if it was recycled
        var entity = localWorld.Create(_entityGroup);
        localWorld.Destroy(entity);
        var recycledEntity = localWorld.Create(_entityGroup);
        var newEntity = localWorld.Create(_entityGroup);

        That(recycledEntity.Id, Is.EqualTo(entity.Id));           // Id was recycled
        That(recycledEntity.Version, Is.EqualTo(2));  // Version was increased
        That(newEntity.Id, Is.Not.EqualTo(recycledEntity.Id));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> references <see cref="Entity"/>s correctly.
    /// </summary>
    [Test]
    public void Reference()
    {
        using var localWorld = World.Create();

        // Create and copy entities
        var entity = localWorld.Create(_entityGroup);
        var entityCopy = entity;
        var nextEntity = localWorld.Create(_entityGroup);

        // Entity should be equal to its own and copy
        That(entity, Is.EqualTo(entityCopy));
        That(entity, Is.Not.EqualTo(nextEntity));
        That(entity == entityCopy, Is.EqualTo(true));
        That(entity == nextEntity, Is.EqualTo(false));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> adjusts its capacity when creating <see cref="Entity"/>s correctly.
    /// </summary>
    [Test]
    public void CapacityTest()
    {
        // Add
        var before = _world.Size;
        for (var index = 0; index < 500; index++)
        {
            _world.Create(_entityGroup);
        }

        // Remove
        for (var index = 0; index < 500; index++)
        {
            _world.Destroy(new Entity(index, _world.Id));
        }

        var after = _world.Size;

        That(after, Is.EqualTo(before));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> reserves memory for <see cref="Entity"/>s correctly.
    /// </summary>
    [Test]
    public void EnsureCapacity()
    {
        using var world = World.Create();
        var amount = 11_000;
        var archetype = world.EnsureCapacity(_entityGroup, amount);

        // Calculation for capacity
        var calculatedChunkSize = Archetype.GetChunkSizeInBytesFor(world.BaseChunkSize, world.BaseChunkEntityCount, _entityGroup);
        var entityCapacityPerChunk = Archetype.GetEntityCountFor(calculatedChunkSize, _entityGroup);
        var requiredEntityCapacity = Math.Ceiling((float)amount / entityCapacityPerChunk) * entityCapacityPerChunk;

        That(world.Size, Is.EqualTo(0));
        That(world.Capacity, Is.EqualTo(archetype.EntityCapacity));
        That(archetype.EntityCount, Is.EqualTo(0));
        That(archetype.EntityCapacity, Is.EqualTo(requiredEntityCapacity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> trims its content correctly.
    /// </summary>
    [Test]
    public void TrimExcess()
    {
        // Fill world
        var amount = 10000;
        using var world = World.Create();
        for (int index = 0; index < amount; index++)
        {
            world.Create<HeavyComponent>();
        }

        // Destroy all but one
        var counter = 0;
        var query = new QueryDescription().WithAll<HeavyComponent>();
        world.Query(in query, entity =>
        {
            if (counter < amount - 1)
            {
                world.Destroy(entity);
            }
            counter++;
        });

        // Trim
        world.TrimExcess();

        var archetype = world.Archetypes[0];
        That(world.Size, Is.EqualTo(1));
        That(world.Capacity, Is.EqualTo(archetype.EntitiesPerChunk));
        That(archetype.ChunkCount, Is.EqualTo(1));
        That(archetype.ChunkCapacity, Is.EqualTo(1));

        That(world.RecycledIds.Count, Is.EqualTo(amount - 1));
    }

    /// <summary>
    ///     Checks that entities created after <see cref="World.TrimExcess"/> never reuse the id of a live <see cref="Entity"/>.
    /// </summary>
    [Test]
    public void TrimExcessKeepsLiveIds()
    {
        using var world = World.Create();
        var entities = new List<Entity>();
        for (var index = 0; index < 10_000; index++)
        {
            entities.Add(world.Create(index));
        }

        var survivors = entities.Skip(9_990).ToList();
        foreach (var entity in entities.Take(9_990))
        {
            world.Destroy(entity);
        }

        world.TrimExcess();

        var created = new List<Entity>();
        for (var index = 0; index < 10_000; index++)
        {
            created.Add(world.Create(-1));
        }

        for (var index = 0; index < survivors.Count; index++)
        {
            That(world.IsAlive(survivors[index]), Is.True);
            That(world.Get<int>(survivors[index]), Is.EqualTo(9_990 + index));
        }

        That(created.Select(entity => entity.Id).Distinct().Count(), Is.EqualTo(created.Count));
        That(created.Select(entity => entity.Id).Intersect(survivors.Select(entity => entity.Id)), Is.Empty);
        That(created.All(entity => world.Get<int>(entity) == -1), Is.True);
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> trims its archetypes correctly and removes them when empty.
    /// </summary>
    [Test]
    public void TrimExcessEmptyArchetypes()
    {
        // Fill world
        var amount = 10000;
        using var world = World.Create();
        for (int index = 0; index < amount; index++)
        {
            world.Create<int>();
            world.Create<byte>();
        }

        // Destroy all of the world entities
        var query = new QueryDescription().WithAll<int>();
        world.Destroy(query);

        // Trim
        world.TrimExcess();

        var archetype = world.Archetypes[0];
        That(world.Archetypes.Count, Is.EqualTo(1));
        That(world.Capacity, Is.EqualTo(archetype.ChunkCount * archetype.EntitiesPerChunk));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> clears itself correctly.
    /// </summary>
    [Test]
    public void Clear()
    {
        // Fill world
        var amount = 1000;
        using var world = World.Create();

        for (int index = 0; index < amount; index++)
        {
            world.Create<int>();
        }

        // Trim
        world.Clear();

        That(world.Size, Is.EqualTo(0));
        That(world.Capacity, Is.EqualTo(0));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> creates different <see cref="Entity"/> with different <see cref="Archetype"/>s correctly.
    /// </summary>
    [Test]
    public void MultipleArchetypesTest()
    {
        var archTypes1 = new ComponentType[] { typeof(Transform) };
        var archTypes2 = new ComponentType[] { typeof(Transform) };

        var entity1 = _world.Create(archTypes1);
        var entity2 = _world.Create(archTypes2);

        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity1)));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> gets <see cref="Entity"/>s correctly.
    /// </summary>
    [Test]
    public void GetEntitesTest()
    {
        // Query
        var archTypes = new ComponentType[] { typeof(Transform) };
        var query = new QueryDescription(all: archTypes);

        // World
        using var world = World.Create();
        var entity = world.Create(archTypes);

        // Get entities
        var entites = new Entity[world.CountEntities(query)];
        world.GetEntities(query, entites.AsSpan());

        That(entites.Count, Is.EqualTo(1));

        // Destroy the one entity
        world.Destroy(entity);
        entites = new Entity[world.CountEntities(query)];
        world.GetEntities(query, entites.AsSpan());

        That(entites.Count, Is.EqualTo(0));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> counts <see cref="Entity"/> correctly.
    /// </summary>
    [Test]
    public void CountEntitiesTest()
    {
        // Query
        var archTypes = new ComponentType[] { typeof(Transform) };
        var query = new QueryDescription(all: archTypes);

        // World
        using var world = World.Create();

        for (int i = 0; i < 2222; i++)
            world.Create(archTypes);

        // count entities
        var count = world.CountEntities(query);

        That(count, Is.EqualTo(2222));
    }
}

// Destroy, Set, Add, Remove operations based on querydescriptions
public partial class WorldTest
{

    /// <summary>
    ///     Checks if the <see cref="World"/> bulk set by using a <see cref="QueryDescription"/> works correctly.
    /// </summary>
    [Test]
    public void SetByQueryDescription()
    {

        var queryDesc = new QueryDescription().WithAll<Transform>();
        _world.Set(in queryDesc, new Transform{ X = 100, Y = 100});
        _world.Query(in queryDesc, (ref Transform transform) =>
        {
            That(transform.X, Is.EqualTo(100));
            That(transform.Y, Is.EqualTo(100));
        });
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> bulk destroy by using a <see cref="QueryDescription"/> works correctly.
    /// </summary>
    [Test]
    public void DestroyByQueryDescription()
    {

        var queryDesc = new QueryDescription().WithAll<Transform>();
        using var world = World.Create();
        for (int index = 0; index < 1000; index++)
        {
            world.Create(_entityGroup);
        }

        world.Destroy(in queryDesc);
        That(world.Size, Is.EqualTo(0));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> bulk add by using a <see cref="QueryDescription"/> works correctly.
    /// </summary>
    [Test]
    public void AddByQueryDescription()
    {
        var withAIQueryDesc = new QueryDescription().WithAll<Ai>();
        var withoutAIQueryDesc = new QueryDescription().WithNone<Ai>();

        using var world = World.Create();
        for (int index = 0; index < 1000; index++)
        {
            world.Create(_entityGroup);
        }

        world.Add<Ai>(in withoutAIQueryDesc);
        That(world.CountEntities(in withAIQueryDesc), Is.EqualTo(1000));
        That(world.CountEntities(in withoutAIQueryDesc), Is.EqualTo(0));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> bulk add by using a <see cref="QueryDescription"/> works correctly and sets the value correctly too.
    /// </summary>
    [Test]
    public void AddByQueryDescriptionValue()
    {
        var withIntQueryDesc = new QueryDescription().WithAll<int>();
        var withoutIntQueryDesc = new QueryDescription().WithNone<int>();

        using var world = World.Create();
        for (int index = 0; index < 1000; index++)
        {
            world.Create(_entityGroup);
        }

        // Create entities with int
        for (int index = 0; index < 1000; index++)
        {
            var entity = world.Create(_entityGroup);
            world.Add(entity,10);
        }

        // Add int to all entities without int
        world.Add(in withoutIntQueryDesc, 100);

        var previousCounter = 0;
        var counter = 0;
        world.Query(in withIntQueryDesc, (ref int i) =>
        {
            if (i == 10) previousCounter++;
            if (i == 100) counter++;
        });

        That(world.CountEntities(in withIntQueryDesc), Is.EqualTo(2000));
        That(world.CountEntities(in withoutIntQueryDesc), Is.EqualTo(0));
        That(previousCounter, Is.EqualTo(1000));
        That(counter, Is.EqualTo(1000));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> bulk remove by using a <see cref="QueryDescription"/> works correctly.
    /// </summary>
    [Test]
    public void RemoveByQueryDescription()
    {
        var withAIQueryDesc = new QueryDescription().WithAll<Ai>();
        var withoutAIQueryDesc = new QueryDescription().WithNone<Ai>();

        using var world = World.Create();
        for (int index = 0; index < 1000; index++)
        {
            world.Create(_entityAiGroup);
        }

        world.Remove<Ai>(in withAIQueryDesc);
        That(world.CountEntities(in withAIQueryDesc), Is.EqualTo(0));
        That(world.CountEntities(in withoutAIQueryDesc), Is.EqualTo(1000));
    }

    /// <summary>
    ///     Checks if the world fills an empty archetype with left capacity correctly
    /// </summary>
    [Test]
    public void FillEmptyArchetypeWithCapacityLeft()
    {
        // Create entities with a single archetype
        for (var i = 0; i < 100; i++)
        {
            _world.Create(new Transform());
        }

        // Create entities with a duplex archetype
        var archetype = _world.Archetypes[0];
        var entityCapacity = archetype.EntityCapacity;
        for (var i = 0; i <= entityCapacity; i++)
        {
            _world.Create(new Transform(), new Rotation());
        }

        // Try move entities from duplex archetype to single archetype
        _world.Remove<Rotation>(new QueryDescription().WithAll<Transform, Rotation>());

        // Just a big value to ensure it goes beyond the original capacity
        // Capacity should grow properly
        entityCapacity = archetype.EntityCapacity;
        for (var i = 0; i <= entityCapacity; i++)
        {
            // Create entities with a duplex archetype
            DoesNotThrow(() => _world.Create(new Transform(), new Rotation()), "Overflow at {0}", i);
        }
    }
}

// Get, Set, Has, Remove, Add
public partial class WorldTest
{

    /// <summary>
    ///     Checks if the <see cref="World"/>s set get and has operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void SetGetAndHas()
    {

        var entity = _world.Create(_entityGroup);
        True(_world.Has<Transform>(entity));

        _world.Set(entity, new Transform { X = 10, Y = 10 });
        ref var transform = ref _world.Get<Transform>(entity);

        That(transform.X, Is.EqualTo(10));
        That(transform.Y, Is.EqualTo(10));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s remove operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void Remove()
    {

        var entity = _world.Create(_entityGroup);
        var entity2 = _world.Create(_entityGroup);
        _world.Remove<Transform>(entity);
        _world.Remove<Transform>(entity2);

        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity)));
        That(_world.GetArchetype(entity).ChunkCount, Is.EqualTo(1));
        That(_world.GetArchetype(entity).Chunks[0].Count, Is.EqualTo(2));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s add operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void Add()
    {
        var entity = _world.Create(_entityGroup);
        var entity2 = _world.Create(_entityGroup);
        _world.Add<Ai>(entity);
        _world.Add<Ai>(entity2);

        _world.TryGetArchetype(_entityAiGroup, out var arch);
        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity)));
        That(arch, Is.EqualTo(_world.GetArchetype(entity)));
    }

    /// <summary>
    ///     Checks if generic TryGet works on entities.
    /// </summary>
    [Test]
    public void TryGet()
    {
        var entity = _world.Create(new Transform());

        That(_world.TryGet(entity, out Transform _), Is.EqualTo(true));
        That(_world.TryGet(entity, out Rotation _), Is.EqualTo(false));
    }

    /// <summary>
    ///     Checks if the non-generic TryGet returns the stored component value.
    /// </summary>
    [Test]
    public void TryGetByComponentType()
    {
        var entity = _world.Create(new Transform { X = 1, Y = 2 });

        That(_world.TryGet(entity, (ComponentType)typeof(Transform), out var component), Is.EqualTo(true));
        That(component, Is.EqualTo(new Transform { X = 1, Y = 2 }));
        That(_world.TryGet(entity, (ComponentType)typeof(Rotation), out _), Is.EqualTo(false));
    }

    [Test]
    public void TryGetRefSuccess()
    {
        var entity = _world.Create(new Transform());

        var aRef = _world.TryGetRef<Transform>(entity, out var exists);

        That(exists, Is.EqualTo(true));
        That(aRef, Is.Not.EqualTo(null));
    }

    [Test]
    public void TryGetRefFail()
    {
        var entity = _world.Create(new Transform());

        _world.TryGetRef<Rotation>(entity, out var exists);

        That(exists, Is.EqualTo(false));
    }
}


// Get, Set, Has, Remove, Add non generic
public partial class WorldTest
{

    /// <summary>
    ///     Checks if the <see cref="World"/>s non generic set get and has operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void SetGetAndHas_NonGeneric()
    {
        var entity = _world.Create(_entityGroup);
        True(_world.Has(entity, typeof(Transform)));

        _world.Set(entity, (object)new Transform { X = 10, Y = 10 });
        var transform = (Transform)_world.Get(entity, typeof(Transform));

        That(transform.X, Is.EqualTo(10));
        That(transform.Y, Is.EqualTo(10));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s non generic remove operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void Remove_NonGeneric()
    {
        var entity = _world.Create(_entityGroup);
        var entity2 = _world.Create(_entityGroup);
        _world.RemoveRange(entity, new ComponentType[]{typeof(Transform)});
        _world.RemoveRange(entity2, new ComponentType[]{typeof(Transform)});

        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity)));
        That(_world.GetArchetype(entity).ChunkCount, Is.EqualTo(1));
        That(_world.GetArchetype(entity).Chunks[0].Count, Is.EqualTo(2));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s non generic add operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void Add_NonGeneric()
    {
        var entity = _world.Create(_entityGroup);
        var entity2 = _world.Create(_entityGroup);
        _world.AddRange(entity, new object[]{new Ai()});
        _world.AddRange(entity2, new object[]{new Ai()});

        _world.TryGetArchetype(_entityAiGroup, out var arch);
        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity)));
        That(arch, Is.EqualTo(_world.GetArchetype(entity)));
    }

    /// <summary>
    ///     Checks if generic TryGet works on entities.
    /// </summary>
    [Test]
    public void TryGet_NonGeneric()
    {
        var entity = _world.Create(new Transform());

        That(_world.TryGet(entity, Component<Transform>.ComponentType, out var xform), Is.EqualTo(true));
        That(_world.TryGet(entity, Component<Rotation>.ComponentType, out var rot), Is.EqualTo(false));
    }
}

/// <summary>
/// Testing generated methods
/// </summary>
public partial class WorldTest
{

    /// <summary>
    ///     Checks if the <see cref="World"/>s source generated create operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void GeneratedCreate()
    {
        var size = _world.Size;
        var entity = _world.Create(new Transform(), new Rotation());

        That(_world.Size, Is.EqualTo(size + 1));
        True(_world.IsAlive(entity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/> creates <see cref="Entity"/> correctly by the generated methods.
    /// </summary>
    [Test]
    public void GeneratedCreateAll()
    {
        var size = 1024;
        using var world = World.Create();

        // Bulk create entities
        var createdEntities = (Span<Entity>)stackalloc Entity[size];
        world.Create(size, new Transform{ X = 10, Y = 10 }, new Rotation { X = 10, Y = 10 });
        world.GetEntities(new QueryDescription(), createdEntities);
        createdEntities.Sort((entity, entity1) => entity.CompareTo(entity1)); // Sorting entities to start from lowest

        // Check if they are correctly setup
        var index = 0;
        foreach (var entity in createdEntities)
        {
            That(entity.Id, Is.EqualTo(index));
            That(world.IsAlive(entity));
            That(entity.Version, Is.EqualTo(1));
            That(world.HasRange(entity, _entityGroup));

            That(world.Get<Transform>(entity), Is.EqualTo(new Transform{ X = 10, Y = 10 }));
            That(world.Get<Rotation>(entity), Is.EqualTo(new Rotation{ X = 10, Y = 10 }));
            index++;
        }

        That(world.Size, Is.EqualTo(size));
        That(world.Capacity, Is.EqualTo(world.Archetypes[0].EntityCapacity));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s source generated set get has operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void GeneratedSetGetAndHas()
    {
        var entity = _world.Create(new Transform { X = 10, Y = 10 }, new Rotation { X = 10, Y = 10 });
        True(_world.Has<Transform, Rotation>(entity));

        _world.Set(entity, new Transform { X = 20, Y = 20 }, new Rotation { X = 20, Y = 20 });
        var references = _world.Get<Transform, Rotation>(entity);
        That(references.t0.X, Is.EqualTo(20));
        That(references.t0.Y, Is.EqualTo(20));
        That(references.t1.X, Is.EqualTo(20));
        That(references.t1.Y, Is.EqualTo(20));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s source generated remove operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void GeneratedRemove()
    {

        var entity = _world.Create(new Transform(), new Rotation(), new Ai());
        var entity2 = _world.Create(new Transform(), new Rotation(), new Ai());
        _world.Remove<Rotation, Ai>(entity);
        _world.Remove<Rotation, Ai>(entity2);

        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity)));
        That(_world.GetArchetype(entity).ChunkCount, Is.EqualTo(1));
        That(_world.GetArchetype(entity).Chunks[0].Count, Is.EqualTo(2));
    }

    /// <summary>
    ///     Checks if the <see cref="World"/>s source generated add operations on <see cref="Entity"/>s works correctly.
    /// </summary>
    [Test]
    public void GeneratedAdd()
    {
        var entity = _world.Create<Transform>();
        var entity2 = _world.Create<Transform>();
        _world.Add<Rotation, Ai>(entity);
        _world.Add<Rotation, Ai>(entity2);

        _world.TryGetArchetype(_entityAiGroup, out var arch);
        That(_world.GetArchetype(entity2), Is.EqualTo(_world.GetArchetype(entity)));
        That(arch, Is.EqualTo(_world.GetArchetype(entity)));
    }

    /// <summary>
    ///     Checks if cached multi-component add and remove operations keep working independent of the order of the generic arguments
    ///     and after their cached target <see cref="Archetype"/> was removed by <see cref="World.TrimExcess"/>.
    /// </summary>
    [Test]
    public void GeneratedAddAndRemoveWithCachedTransitions()
    {
        using var world = World.Create();

        // Keeps the source archetype and therefore its cached transitions alive.
        world.Create<Transform>();

        for (var round = 0; round < 2; round++)
        {
            var entity = world.Create(new Transform { X = round });
            world.Add(entity, new Rotation { X = 10 + round }, new Ai());
            That(world.Has<Transform, Rotation, Ai>(entity), Is.True);
            That(world.Get<Rotation>(entity).X, Is.EqualTo(10 + round));
            That(world.CountEntities(new QueryDescription().WithAll<Rotation, Ai>()), Is.EqualTo(1));

            // The reversed order resolves to the same transition.
            world.Remove<Ai, Rotation>(entity);
            That(world.Has<Transform>(entity), Is.True);
            That(world.Has<Rotation>(entity), Is.False);
            That(world.Has<Ai>(entity), Is.False);
            That(world.Get<Transform>(entity).X, Is.EqualTo(round));

            // Removes the now empty target archetype, cached transitions to it must not be used anymore.
            world.TrimExcess();
        }
    }
    
    /// <summary>
    ///     Checks if the <see cref="World"/> is copied correctly over a new instance.
    /// </summary>
    [Test]
    public void Copy()
    {
        using var source = World.Create();
        source.Create(new Transform(), new Rotation());
        source.Create(new Transform(), new Rotation());
        source.Create(new Transform());
        source.Create(new Transform(), new Rotation());
        source.Create(new Rotation());
        source.Create(new Transform());

        var copy = source.Copy();

        That(copy.Size, Is.EqualTo(source.Size));
        That(copy.Capacity, Is.EqualTo(source.Capacity));
        That(copy.Archetypes.Count, Is.EqualTo(source.Archetypes.Count));
        //same amount of entities per archetype
        for (var index = 0; index < copy.Archetypes.Items.Count; index++)
        {
            var copyArchetype = copy.Archetypes.Items[index];
            var sourceArchetypeExists = source.TryGetArchetype(copyArchetype.Signature, out var sourceArchetype);
            That(sourceArchetypeExists, Is.True);
            That(sourceArchetype, Is.Not.Null);
            That(copyArchetype.Count, Is.EqualTo(sourceArchetype.Count));
            That(copyArchetype.EntityCount, Is.EqualTo(sourceArchetype.EntityCount));
        }
    }
    
    /// <summary>
    ///     Checks if the <see cref="World"/> is copied correctly over a new instance, skipping empty archetypes.
    /// </summary>
    [Test]
    public void CopySkipping()
    {
        using var source = World.Create();
        source.Create(new Transform(), new Rotation());
        source.Create(new Transform(), new Rotation());
        source.Create(new Transform());
        source.Create(new Transform(), new Rotation());
        source.Create(new Transform());
        source.Create(new Transform());
        //this will cause one archetype to be empty and ignored in the copy
        source.Destroy(source.Create(new Rotation()));

        var copy = source.Copy();

        That(copy.Size, Is.EqualTo(source.Size));
        //LessThan because one archetype got skipped
        That(copy.Capacity, Is.LessThan(source.Capacity));
        That(copy.Archetypes.Count, Is.LessThan(source.Archetypes.Count));
        //same amount of entities per archetype
        for (var index = 0; index < copy.Archetypes.Items.Count; index++)
        {
            var copyArchetype = copy.Archetypes.Items[index];
            var sourceArchetypeExists = source.TryGetArchetype(copyArchetype.Signature, out var sourceArchetype);
            That(sourceArchetypeExists, Is.True);
            That(sourceArchetype, Is.Not.Null);
            That(copyArchetype.Count, Is.EqualTo(sourceArchetype.Count));
            That(copyArchetype.EntityCount, Is.EqualTo(sourceArchetype.EntityCount));
        }
    }

    /// <summary>
    ///     Creates a <see cref="World"/> whose <see cref="Entity"/>s are spread over several <see cref="Chunk"/>s of two <see cref="Archetype"/>s, with one recycled id
    ///     and one empty <see cref="Archetype"/> that the copy skips, so the <see cref="Archetype"/> ids of the source and the copy differ.
    /// </summary>
    /// <param name="entities">The alive <see cref="Entity"/>s.</param>
    /// <returns>The created <see cref="World"/>.</returns>
    private static World CreateCopySource(out List<Entity> entities)
    {
        var world = World.Create();
        world.Destroy(world.Create(new Rotation()));

        entities = new List<Entity> { world.Create(new Transform { X = 0 }) };
        var count = 4 * world.GetArchetype(entities[0]).EntitiesPerChunk;
        for (var index = 1; index < count; index++)
        {
            entities.Add(index % 2 == 0
                ? world.Create(new Transform { X = index })
                : world.Create(new Transform { X = index }, new Rotation { X = index }));
        }

        world.Destroy(entities[1]);
        entities.RemoveAt(1);
        return world;
    }

    /// <summary>
    ///     Checks if the <see cref="Entity"/>s of a copied <see cref="World"/> can be accessed in the copy.
    /// </summary>
    [Test]
    public void CopyKeepsEntities()
    {
        using var source = CreateCopySource(out var entities);
        using var copy = source.Copy();
        That(source.GetArchetype(entities[0]).Count, Is.GreaterThan(0), "The entities should fill more than one chunk, Count is the index of the last used chunk.");

        foreach (var entity in entities)
        {
            That(copy.IsAlive(entity), Is.True);
            That(copy.Get<Transform>(entity).X, Is.EqualTo(source.Get<Transform>(entity).X));
            That(copy.Has<Rotation>(entity), Is.EqualTo(source.Has<Rotation>(entity)));
        }

        // Changes to the copy do not affect the source.
        copy.Destroy(entities[0]);
        That(copy.IsAlive(entities[0]), Is.False);
        That(source.IsAlive(entities[0]), Is.True);
    }

    /// <summary>
    ///     Checks if new <see cref="Entity"/>s in a copied <see cref="World"/> do not reuse the ids of copied ones,
    ///     for the recycled id as well as for the new ids after it.
    /// </summary>
    [Test]
    public void CopyDoesNotReuseAliveIds()
    {
        using var source = CreateCopySource(out var entities);
        using var copy = source.Copy();

        var created = new List<Entity>();
        for (var index = 0; index < entities.Count; index++)
        {
            created.Add(copy.Create(new Transform { X = -1 }));
        }

        var ids = entities.Concat(created).Select(entity => entity.Id).ToList();
        That(ids.Distinct().Count(), Is.EqualTo(ids.Count));
        That(entities.Concat(created).All(entity => copy.IsAlive(entity)), Is.True);
        That(copy.Size, Is.EqualTo(entities.Count * 2));
    }
}
