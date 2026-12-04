namespace Arch.Core;

/// <summary>
///     The <see cref="StructuralRowIterator"/> struct
///     wraps the <see cref="StructuralRowEnumerator"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator
{
    private readonly StructuralChunk _chunk;
    private readonly ReadOnlySpan<ComponentType> _carriedTypes;

    internal StructuralRowIterator(StructuralChunk chunk, ReadOnlySpan<ComponentType> carriedTypes)
    {
        _chunk = chunk;
        _carriedTypes = carriedTypes;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator GetEnumerator()
    {
        return new StructuralRowEnumerator(_chunk, _carriedTypes);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> from the last to the first one and skips rows that were removed during the pass.
///     The tombstone counter of the archetype is read once per row and only then are rows looked at, so a pass that removes nothing never reads the entities.
///     If it was given <see cref="ComponentType"/>s, it also carries their values over to the new row of a visited entity that the loop moved,
///     like the generic <see cref="StructuralRowEnumerator{T0}"/>s do, but for any amount of components.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator
{
    private readonly StructuralChunk _chunk;
    private readonly ReadOnlySpan<ComponentType> _carriedTypes;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk, ReadOnlySpan<ComponentType> carriedTypes)
    {
        _chunk = chunk;
        _carriedTypes = carriedTypes;
        _row = chunk.RowCount;
        _tombstonesHandled = chunk.Archetype.TombstoneCount;
    }

    /// <summary>
    ///     The row the enumerator is at.
    /// </summary>
    public readonly nint Current
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => _row;
    }

    /// <summary>
    ///     Moves to the next row that was not removed, after carrying over the row that was visited last.
    /// </summary>
    /// <returns>True if there is one, otherwise false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool MoveNext()
    {
        var tombstones = _chunk.Archetype.TombstoneCount;
        if (tombstones != _tombstonesHandled)
        {
            _tombstonesHandled = tombstones;
            CarryOverVisitedRow();
        }

        while (--_row >= 0)
        {
            if (tombstones == 0 || !_chunk.IsRemoved(_row))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///     Carries over the row that was visited last if the loop left it by a <c>break</c> or an exception.
    ///     A foreach loop calls it on its own.
    /// </summary>
    public void Dispose()
    {
        var tombstones = _chunk.Archetype.TombstoneCount;
        if (tombstones != _tombstonesHandled)
        {
            _tombstonesHandled = tombstones;
            CarryOverVisitedRow();
        }
    }

    private readonly void CarryOverVisitedRow()
    {
        if (!_carriedTypes.IsEmpty)
        {
            StructuralPass.CarryOver(_chunk.World, in _chunk, _row, _carriedTypes);
        }
    }
}
