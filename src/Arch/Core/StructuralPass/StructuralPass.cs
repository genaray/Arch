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
///     Other queries must not iterate those archetypes while a pass is running, they would see the removed rows.
/// </summary>
/// <example>
///     <code>
///     using var pass = world.BeginStructuralPass(in description);
///     foreach (var chunk in pass.Chunks)
///     {
///         foreach (var row in chunk.Rows)
///         {
///             ref var health = ref chunk.Chunk.Get&lt;Health&gt;((int)row);
///             if (health.Value &lt;= 0) world.Destroy(chunk.Chunk.Entity((int)row));
///         }
///     }
///     </code>
/// </example>
public readonly ref struct StructuralPass
{
    private readonly World _world;
    private readonly Archetype[] _archetypes;
    private readonly int _archetypeCount;

    internal StructuralPass(World world, Archetype[] archetypes, int archetypeCount)
    {
        _world = world;
        _archetypes = archetypes;
        _archetypeCount = archetypeCount;
    }

    /// <summary>
    ///     The chunks to visit, from the last to the first one of every archetype.
    /// </summary>
    public StructuralChunkIterator Chunks => new(_archetypes, _archetypeCount);

    /// <summary>
    ///     Ends the pass and closes up the iterated archetypes.
    /// </summary>
    public void Dispose()
    {
        _world.EndStructuralPass(_archetypes, _archetypeCount);
    }
}

/// <summary>
///     The <see cref="StructuralChunkIterator"/> struct
///     wraps the <see cref="StructuralChunkEnumerator"/> for using it in foreach loops.
/// </summary>
public readonly ref struct StructuralChunkIterator
{
    private readonly Archetype[] _archetypes;
    private readonly int _archetypeCount;

    internal StructuralChunkIterator(Archetype[] archetypes, int archetypeCount)
    {
        _archetypes = archetypes;
        _archetypeCount = archetypeCount;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralChunkEnumerator"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralChunkEnumerator"/> instance.</returns>
    public StructuralChunkEnumerator GetEnumerator()
    {
        return new StructuralChunkEnumerator(_archetypes, _archetypeCount);
    }
}

/// <summary>
///     The <see cref="StructuralChunkEnumerator"/> struct
///     walks the chunks of the archetypes of a <see cref="StructuralPass"/>, each from its last chunk to its first one, and skips chunks without rows to visit.
/// </summary>
public ref struct StructuralChunkEnumerator
{
    private readonly Archetype[] _archetypes;
    private readonly int _archetypeCount;
    private int _archetypeIndex;
    private int _chunkIndex;

    internal StructuralChunkEnumerator(Archetype[] archetypes, int archetypeCount)
    {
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
    public bool MoveNext()
    {
        while (MoveToNextChunk())
        {
            Current = new StructuralChunk(_archetypes[_archetypeIndex], _chunkIndex);
            if (Current.RowCount > 0)
            {
                return true;
            }
        }

        return false;
    }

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

            _chunkIndex = _archetypes[_archetypeIndex].PassLastChunkIndex;
        }

        return true;
    }
}
