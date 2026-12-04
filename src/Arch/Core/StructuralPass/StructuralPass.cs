namespace Arch.Core;

/// <summary>
///     The <see cref="StructuralPass"/> struct
///     lets a query add, remove and destroy entities while it iterates, also entities it has not visited yet.
///     <list type="bullet">
///         <item>Every entity is visited at most once.</item>
///         <item>An entity that is destroyed or moved to another archetype before its turn is skipped.</item>
///         <item>Entities created or moved into a matching archetype during the pass are not visited by it.</item>
///         <item>The components a job gets by <c>ref</c> stay usable when the job moves the entity it visits, their last values are carried over to the entity's new row.</item>
///     </list>
///     Rows of the iterated archetypes are not shifted during the pass, the archetypes are closed up when it is disposed.
///     Queries and bulk operations over those archetypes throw until then, they would see the removed rows.
/// </summary>
/// <remarks>
///     Most code does not need to handle a pass by hand, <c>World.StructuralQuery</c>, <c>World.InlineStructuralQuery</c> and <c>World.InlineStructuralEntityQuery</c> do it.
///     Use <see cref="World.BeginStructuralPass(in QueryDescription)"/> for custom loops.
///     <list type="bullet">
///         <item>Walk the rows with <see cref="StructuralChunk.Rows()"/> or its overloads, they skip removed rows and carry values over, otherwise check <see cref="StructuralChunk.IsRemoved"/> yourself.</item>
///         <item>
///             A component that the job holds by <c>ref</c> and writes after it moved the entity reaches the entity again,
///             but a <c>world.Set</c> on that component after the move is overwritten by the carried over value.
///         </item>
///         <item>A pass is not thread safe and must not be nested over the same archetypes, that throws.</item>
///         <item>
///             Keep the loop over the rows of a chunk in a method of its own and not in the one that owns the pass.
///             The pass is disposed by a try-finally block, and the JIT then tends to keep the variables of a loop in the same method on the stack, which made loops up to 40 percent slower.
///         </item>
///     </list>
/// </remarks>
/// <example>
///     <code>
///     using var pass = world.BeginStructuralPass(in description);
///     foreach (var chunk in pass.Chunks)
///     {
///         foreach (var row in chunk.Rows&lt;Health&gt;())
///         {
///             ref var health = ref chunk.Chunk.Get&lt;Health&gt;(row);
///             if (health.Value &lt;= 0) world.Destroy(chunk.Chunk.Entity(row));
///         }
///     }
///     </code>
/// </example>
public readonly ref partial struct StructuralPass
{
    /// <summary>
    ///     The <see cref="World"/> the pass runs in.
    /// </summary>
    private readonly World _world;

    /// <summary>
    ///     The archetypes the pass iterates, a pooled array that is returned when the pass ends.
    /// </summary>
    private readonly Archetype[] _archetypes;

    /// <summary>
    ///     The amount of archetypes in <see cref="_archetypes"/>, the array can be longer.
    /// </summary>
    private readonly int _archetypeCount;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StructuralPass"/> struct.
    ///     The archetypes must already have begun the pass, see <see cref="World.BeginStructuralPass(Query)"/>.
    /// </summary>
    /// <param name="world">The <see cref="World"/> the pass runs in.</param>
    /// <param name="archetypes">The archetypes to iterate, a pooled array.</param>
    /// <param name="archetypeCount">The amount of archetypes in <paramref name="archetypes"/>.</param>
    internal StructuralPass(World world, Archetype[] archetypes, int archetypeCount)
    {
        _world = world;
        _archetypes = archetypes;
        _archetypeCount = archetypeCount;
    }

    /// <summary>
    ///     The chunks to visit, from the last to the first one of every archetype.
    /// </summary>
    public StructuralChunkIterator Chunks => new(_world, _archetypes, _archetypeCount);

    /// <summary>
    ///     Ends the pass and closes up the iterated archetypes.
    ///     A pass is disposed once, a using statement does that.
    /// </summary>
    public void Dispose()
    {
        _world.EndStructuralPass(_archetypes, _archetypeCount);
    }

    /// <summary>
    ///     Finds out where the entity of a visited row went, if the loop moved it.
    ///     Shared by all <c>CarryOver</c> methods, so the lookup exists once.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row, which must be inside the chunk.</param>
    /// <param name="found">
    ///     True if the entity was moved to another archetype.
    ///     False if the row is not a tombstone, which is the case if something else was removed, or if the entity was destroyed.
    /// </param>
    /// <returns>The <see cref="EntityData"/> of the entity, which tells its new archetype and slot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static ref EntityData FindMovedEntity(World world, in StructuralChunk chunk, nint row, out bool found)
    {
        if (!chunk.Chunk.TryGetRemovedEntity(row, out var entity))
        {
            found = false;
            return ref Unsafe.NullRef<EntityData>();
        }

        return ref world.IsAlive(entity, out found);
    }

    /// <summary>
    ///     Carries the last values of the components of the given types of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    ///     Does nothing if something else than the visited entity was removed, or if that entity was destroyed.
    ///     It is slower than the generic overloads, because it looks the components up at runtime, but it only does so for rows that were moved.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row, which must be inside the chunk.</param>
    /// <param name="types">The <see cref="ComponentType"/>s of the components the loop wrote to.</param>
    public static void CarryOver(World world, in StructuralChunk chunk, nint row, ReadOnlySpan<ComponentType> types)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        Chunk.CopyComponents(ref chunk.Chunk, row, ref newChunk, entityData.Slot.Index, types);
    }
}

/// <summary>
///     The <see cref="StructuralChunkIterator"/> struct
///     wraps the <see cref="StructuralChunkEnumerator"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralChunkIterator
{
    private readonly World _world;
    private readonly Archetype[] _archetypes;
    private readonly int _archetypeCount;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StructuralChunkIterator"/> struct.
    /// </summary>
    /// <param name="world">The <see cref="World"/> the pass runs in.</param>
    /// <param name="archetypes">The archetypes to iterate.</param>
    /// <param name="archetypeCount">The amount of archetypes in <paramref name="archetypes"/>.</param>
    internal StructuralChunkIterator(World world, Archetype[] archetypes, int archetypeCount)
    {
        _world = world;
        _archetypes = archetypes;
        _archetypeCount = archetypeCount;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralChunkEnumerator"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralChunkEnumerator"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralChunkEnumerator GetEnumerator()
    {
        return new StructuralChunkEnumerator(_world, _archetypes, _archetypeCount);
    }
}

/// <summary>
///     The <see cref="StructuralChunkEnumerator"/> struct
///     walks the chunks of the archetypes of a <see cref="StructuralPass"/>, each from its last chunk to its first one, and skips chunks without rows to visit.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralChunkEnumerator
{
    private readonly World _world;
    private readonly Archetype[] _archetypes;
    private readonly int _archetypeCount;
    private int _archetypeIndex;
    private int _chunkIndex;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StructuralChunkEnumerator"/> struct.
    /// </summary>
    /// <param name="world">The <see cref="World"/> the pass runs in.</param>
    /// <param name="archetypes">The archetypes to iterate.</param>
    /// <param name="archetypeCount">The amount of archetypes in <paramref name="archetypes"/>.</param>
    internal StructuralChunkEnumerator(World world, Archetype[] archetypes, int archetypeCount)
    {
        _world = world;
        _archetypes = archetypes;
        _archetypeCount = archetypeCount;
        _archetypeIndex = -1;
        _chunkIndex = -1;
        Current = default;
    }

    /// <summary>
    ///     The <see cref="StructuralChunk"/> the enumerator is at.
    /// </summary>
    public StructuralChunk Current { get; private set; }

    /// <summary>
    ///     Moves to the next <see cref="StructuralChunk"/> that has rows to visit.
    /// </summary>
    /// <returns>True if there is one, otherwise false.</returns>
    [SkipLocalsInit]
    public bool MoveNext()
    {
        while (MoveToNextChunk())
        {
            Current = new StructuralChunk(_world, _archetypes[_archetypeIndex], _chunkIndex);
            if (Current.RowCount > 0)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Moves one chunk back, into the previous archetype if the current one has none left.
    /// </summary>
    /// <returns>True if there is a chunk, false if all archetypes are done.</returns>
    private bool MoveToNextChunk()
    {
        _chunkIndex--;

        // The current archetype has no chunks left, continue with the next one from its last chunk on.
        while (_chunkIndex < 0)
        {
            _archetypeIndex++;
            if (_archetypeIndex >= _archetypeCount)
            {
                return false;
            }

            _chunkIndex = _archetypes[_archetypeIndex].Snapshot.LastChunkIndex;
        }

        return true;
    }
}
