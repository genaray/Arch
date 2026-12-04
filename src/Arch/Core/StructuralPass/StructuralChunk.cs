namespace Arch.Core;

/// <summary>
///     The <see cref="StructuralChunk"/> struct
///     is one <see cref="Chunk"/> of an <see cref="Archetype"/> as a <see cref="StructuralPass"/> sees it.
///     It knows how many rows the pass has to visit and re-reads the <see cref="Chunk"/> on every access,
///     because structural changes inside the pass can reallocate the chunks of an archetype.
/// </summary>
public readonly struct StructuralChunk
{
    internal StructuralChunk(Archetype archetype, int index)
    {
        Archetype = archetype;
        Index = index;
        RowCount = archetype.RowsToVisitIn(index);
    }

    /// <summary>
    ///     The <see cref="Archetype"/> the <see cref="Chunk"/> belongs to.
    /// </summary>
    public Archetype Archetype { get; }

    /// <summary>
    ///     The index of the <see cref="Chunk"/> inside its <see cref="Archetype"/>.
    /// </summary>
    public int Index { get; }

    /// <summary>
    ///     The amount of rows to visit, including the ones removed during the pass.
    ///     Rows added during the pass are not part of it.
    /// </summary>
    public int RowCount { get; }

    /// <summary>
    ///     The <see cref="Chunk"/> itself.
    /// </summary>
    public ref Chunk Chunk => ref Archetype.GetChunk(Index);

    /// <summary>
    ///     The rows to visit, from the last to the first one, without the rows removed during the pass.
    /// </summary>
    public StructuralRowIterator Rows => new(Archetype, Index, RowCount);
}

/// <summary>
///     The <see cref="StructuralRowIterator"/> struct
///     wraps the <see cref="StructuralRowEnumerator"/> for using it in foreach loops.
/// </summary>
public readonly struct StructuralRowIterator
{
    private readonly Archetype _archetype;
    private readonly int _chunkIndex;
    private readonly int _rowCount;

    internal StructuralRowIterator(Archetype archetype, int chunkIndex, int rowCount)
    {
        _archetype = archetype;
        _chunkIndex = chunkIndex;
        _rowCount = rowCount;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator"/> instance.</returns>
    public StructuralRowEnumerator GetEnumerator()
    {
        return new StructuralRowEnumerator(_archetype, _chunkIndex, _rowCount);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> from the last to the first one and skips rows that were removed during the pass.
///     Removed rows are only looked up once the archetype has any, so a pass that changes nothing never reads the entities.
/// </summary>
public struct StructuralRowEnumerator
{
    private readonly Archetype _archetype;
    private readonly int _chunkIndex;
    private nint _row;

    internal StructuralRowEnumerator(Archetype archetype, int chunkIndex, int rowCount)
    {
        _archetype = archetype;
        _chunkIndex = chunkIndex;
        _row = rowCount;
    }

    /// <summary>
    ///     The row the enumerator is at.
    /// </summary>
    public nint Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _row;
    }

    /// <summary>
    ///     Moves to the next row that is not removed.
    /// </summary>
    /// <returns>True if there is one, otherwise false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        while (--_row >= 0)
        {
            if (_archetype.TombstoneCount == 0 || !_archetype.IsTombstone(_chunkIndex, (int)_row))
            {
                return true;
            }
        }

        return false;
    }
}
