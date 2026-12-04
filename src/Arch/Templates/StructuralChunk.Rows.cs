
namespace Arch.Core;

public readonly partial struct StructuralChunk
{
    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0}"/>.</returns>
    public StructuralRowIterator<T0> Rows<T0>()
    {
        return new StructuralRowIterator<T0>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1}"/>.</returns>
    public StructuralRowIterator<T0, T1> Rows<T0, T1>()
    {
        return new StructuralRowIterator<T0, T1>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2> Rows<T0, T1, T2>()
    {
        return new StructuralRowIterator<T0, T1, T2>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3> Rows<T0, T1, T2, T3>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3, T4</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3, T4> Rows<T0, T1, T2, T3, T4>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3, T4>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3, T4, T5</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3, T4, T5> Rows<T0, T1, T2, T3, T4, T5>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3, T4, T5>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3, T4, T5, T6</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6> Rows<T0, T1, T2, T3, T4, T5, T6>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3, T4, T5, T6, T7</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6, T7}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7> Rows<T0, T1, T2, T3, T4, T5, T6, T7>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3, T4, T5, T6, T7, T8</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7, T8> Rows<T0, T1, T2, T3, T4, T5, T6, T7, T8>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7, T8>(this);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes <c>T0, T1, T2, T3, T4, T5, T6, T7, T8, T9</c> by <c>ref</c>.
    ///     If the loop moves the entity of a row, for example by adding a component, the last values of those components are carried over to the entity's new row.
    ///     That happens when the enumerator moves on or is disposed, so the loop does not have to do anything for it.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/>.</returns>
    public StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> Rows<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>()
    {
        return new StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(this);
    }

}

/// <summary>
///     The <see cref="StructuralRowIterator{T0}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3, T4>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3, T4> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3, T4>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3, T4</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3, T4>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3, T4, T5>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3, T4, T5> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3, T4, T5>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3, T4, T5</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3, T4, T5>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3, T4, T5, T6</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6, T7}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3, T4, T5, T6, T7</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6, T7>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6, T7>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7, T8>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7, T8> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7, T8>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3, T4, T5, T6, T7, T8</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7, T8>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6, T7, T8>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6, T7, T8>(_chunk.World, in _chunk, _row);
        }
    }
}

/// <summary>
///     The <see cref="StructuralRowIterator{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> struct
///     wraps the <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for using it in foreach loops.
/// </summary>
[SkipLocalsInit]
public readonly ref struct StructuralRowIterator<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    private readonly StructuralChunk _chunk;

    internal StructuralRowIterator(StructuralChunk chunk)
    {
        _chunk = chunk;
    }

    /// <summary>
    ///     Creates a new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/>.
    /// </summary>
    /// <returns>The new <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> instance.</returns>
    [SkipLocalsInit]
    public StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> GetEnumerator()
    {
        return new StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(_chunk);
    }
}

/// <summary>
///     The <see cref="StructuralRowEnumerator{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> struct
///     walks the rows of a <see cref="StructuralChunk"/> like the <see cref="StructuralRowEnumerator"/>
///     and carries the components <c>T0, T1, T2, T3, T4, T5, T6, T7, T8, T9</c> of a row over to the new row of its entity if the loop moved that entity.
///     The tombstone counter of the archetype is read once per row, the carrying over is only looked at if it changed.
/// </summary>
[SkipLocalsInit]
public ref struct StructuralRowEnumerator<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
{
    private readonly StructuralChunk _chunk;
    private nint _row;
    private int _tombstonesHandled;

    internal StructuralRowEnumerator(StructuralChunk chunk)
    {
        _chunk = chunk;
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(_chunk.World, in _chunk, _row);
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
            StructuralPass.CarryOver<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(_chunk.World, in _chunk, _row);
        }
    }
}
