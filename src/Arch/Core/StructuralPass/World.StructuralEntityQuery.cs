namespace Arch.Core;

/// <summary>
///     The structural queries that only visit entities and need no components.
///     They are the counterparts of <see cref="World.Query(in QueryDescription, ForEach)"/> and <see cref="World.InlineQuery{T}(in QueryDescription, ref T)"/>.
/// </summary>
public partial class World
{
    /// <summary>
    ///     Calls a <see cref="ForEach"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query(in QueryDescription, ForEach)"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach"/> delegate.</param>
    public void StructuralQuery(in QueryDescription description, ForEach forEach)
    {
        StructuralQuery(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery(in QueryDescription, ForEach)"/>
    /// <param name="query">The <see cref="Core.Query"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach"/> delegate.</param>
    public void StructuralQuery(Query query, ForEach forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="ForEach"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see the generic <c>ForEachStructuralChunk</c> methods.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk(StructuralChunk chunk, ForEach forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        foreach (var entityIndex in chunk.Rows())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            forEach(entity);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEach"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineQuery{T}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <typeparam name="T">A struct implementation of the <see cref="IForEach"/> interface which is called on each <see cref="Entity"/> found.</typeparam>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    public void InlineStructuralQuery<T>(in QueryDescription description) where T : struct, IForEach
    {
        InlineStructuralQuery<T>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralQuery{T}(in QueryDescription)"/>
    /// <param name="query">The <see cref="Core.Query"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    public void InlineStructuralQuery<T>(Query query) where T : struct, IForEach
    {
        var iForEach = new T();
        InlineStructuralQuery(query, ref iForEach);
    }

    /// <summary>
    ///     Calls the passed <see cref="IForEach"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineQuery{T}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <typeparam name="T">A struct implementation of the <see cref="IForEach"/> interface which is called on each <see cref="Entity"/> found.</typeparam>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    public void InlineStructuralQuery<T>(in QueryDescription description, ref T iForEach) where T : struct, IForEach
    {
        InlineStructuralQuery(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralQuery{T}(in QueryDescription, ref T)"/>
    /// <param name="query">The <see cref="Core.Query"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    public void InlineStructuralQuery<T>(Query query, ref T iForEach) where T : struct, IForEach
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralChunk(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEach"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see the generic <c>InlineStructuralChunk</c> methods.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralChunk<T>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEach
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        foreach (var entityIndex in chunk.Rows())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            iForEach.Update(entity);
        }
    }
}
