namespace Arch.Core;

/// <summary>
///     The <see cref="StructuralChunk"/> struct
///     is one <see cref="Chunk"/> of an <see cref="Archetype"/> as a <see cref="StructuralPass"/> sees it.
///     It knows how many rows the pass has to visit and re-reads the <see cref="Chunk"/> on every access,
///     because structural changes inside the pass can reallocate the chunks of an archetype.
///     Its rows are walked with <see cref="Rows()"/> or, if the loop writes components by <c>ref</c>, with <c>Rows&lt;T0, T1, ...&gt;()</c>
///     or, for any amount of components, with <see cref="Rows(ReadOnlySpan{ComponentType})"/>.
/// </summary>
public readonly partial struct StructuralChunk
{
    /// <summary>
    ///     Initializes a new instance of the <see cref="StructuralChunk"/> struct.
    /// </summary>
    /// <param name="world">The <see cref="World"/> the <see cref="Archetype"/> belongs to.</param>
    /// <param name="archetype">The <see cref="Archetype"/> the <see cref="Chunk"/> belongs to.</param>
    /// <param name="index">The index of the <see cref="Chunk"/> inside the <see cref="Archetype"/>.</param>
    internal StructuralChunk(World world, Archetype archetype, int index)
    {
        World = world;
        Archetype = archetype;
        Index = index;
        RowCount = archetype.RowsToVisitIn(index);
    }

    /// <summary>
    ///     The <see cref="World"/> the <see cref="Archetype"/> belongs to.
    /// </summary>
    internal World World { get; }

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
    public ref Chunk Chunk
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => ref Archetype.GetChunk(Index);
    }

    /// <summary>
    ///     The rows to visit, from the last to the first one like the <see cref="EntityEnumerator"/> walks them.
    ///     Rows whose entity was destroyed or moved to another archetype during the pass are skipped.
    ///     Use <c>Rows&lt;T0, T1, ...&gt;()</c> if the loop moves the entity it visits and keeps writing to components it holds references to.
    /// </summary>
    /// <returns>The <see cref="StructuralRowIterator"/>.</returns>
    public StructuralRowIterator Rows()
    {
        return new StructuralRowIterator(this, default);
    }

    /// <summary>
    ///     The rows to visit, like <see cref="Rows()"/>, for a loop that writes components of the given types and may move the entity it visits.
    ///     The last values of those components are carried over to the entity's new row when the enumerator moves on or is disposed.
    ///     It is not limited to a fixed amount of components like <c>Rows&lt;T0, T1, ...&gt;()</c>, but looks the components up at runtime, which is slower.
    ///     Meant for generated code, keep the types in a static array.
    /// </summary>
    /// <param name="carriedTypes">The <see cref="ComponentType"/>s of the components to carry over.</param>
    /// <returns>The <see cref="StructuralRowIterator"/>.</returns>
    public StructuralRowIterator Rows(ReadOnlySpan<ComponentType> carriedTypes)
    {
        return new StructuralRowIterator(this, carriedTypes);
    }

    /// <summary>
    ///     Checks if the entity of a row was removed during the pass, such a row must not be visited.
    ///     The enumerators of <see cref="Rows()"/> do that on their own.
    /// </summary>
    /// <param name="row">The row.</param>
    /// <returns>True if the entity was destroyed or moved to another archetype, otherwise false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsRemoved(nint row)
    {
        return Chunk.IsTombstone(row);
    }
}
