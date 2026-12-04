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

    /// <summary>
    ///     Initializes a new instance of the <see cref="StructuralRowIterator"/> struct.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/> whose rows are walked.</param>
    /// <param name="carriedTypes">The <see cref="ComponentType"/>s to carry over, empty to carry nothing.</param>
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
    // The state is kept in separate fields and not as a StructuralChunk. The JIT keeps the fields of a struct local in registers only if there are few of them,
    // with a nested struct the row counter lived on the stack and every row of the loop paid for it.

    /// <summary>
    ///     The <see cref="World"/> of the pass.
    /// </summary>
    private readonly World _world;

    /// <summary>
    ///     The <see cref="Archetype"/> of the walked <see cref="Chunk"/>, its tombstone counter tells if the loop removed something.
    /// </summary>
    private readonly Archetype _archetype;

    /// <summary>
    ///     The index of the walked <see cref="Chunk"/> inside the <see cref="_archetype"/>.
    /// </summary>
    private readonly int _chunkIndex;

    /// <summary>
    ///     The <see cref="ComponentType"/>s to carry over, empty to carry nothing.
    /// </summary>
    private readonly ReadOnlySpan<ComponentType> _carriedTypes;

    /// <summary>
    ///     The row the enumerator is at.
    /// </summary>
    private nint _row;

    /// <summary>
    ///     The value of the tombstone counter the last carry over looked at, a different one means the loop removed something.
    /// </summary>
    private int _tombstonesHandled;

    /// <summary>
    ///     Initializes a new instance of the <see cref="StructuralRowEnumerator"/> struct.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/> whose rows are walked.</param>
    /// <param name="carriedTypes">The <see cref="ComponentType"/>s to carry over, empty to carry nothing.</param>
    internal StructuralRowEnumerator(StructuralChunk chunk, ReadOnlySpan<ComponentType> carriedTypes)
    {
        _world = chunk.World;
        _archetype = chunk.Archetype;
        _chunkIndex = chunk.Index;
        _carriedTypes = carriedTypes;
        _row = chunk.RowCount;
        _tombstonesHandled = _archetype.TombstoneCount;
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
        var tombstones = _archetype.TombstoneCount;
        if (tombstones != _tombstonesHandled)
        {
            _tombstonesHandled = tombstones;
            CarryOverVisitedRow();
        }

        while (--_row >= 0)
        {
            if (tombstones == 0 || !_archetype.GetChunk(_chunkIndex).IsTombstone(_row))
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
        var tombstones = _archetype.TombstoneCount;
        if (tombstones != _tombstonesHandled)
        {
            _tombstonesHandled = tombstones;
            CarryOverVisitedRow();
        }
    }

    /// <summary>
    ///     Carries the visited row over, see <see cref="StructuralPass.CarryOver(World, in StructuralChunk, nint, ReadOnlySpan{ComponentType})"/>.
    ///     Does nothing if the enumerator was given no <see cref="ComponentType"/>s.
    ///     It is rarely needed and kept out of the loop on purpose, see <see cref="StructuralRowEnumerator{T0}"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private readonly void CarryOverVisitedRow()
    {
        if (_carriedTypes.IsEmpty)
        {
            return;
        }

        var chunk = new StructuralChunk(_world, _archetype, _chunkIndex);
        StructuralPass.CarryOver(_world, in chunk, _row, _carriedTypes);
    }
}
