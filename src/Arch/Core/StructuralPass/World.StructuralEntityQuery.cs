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
        var job = new StructuralForEachJob(forEach);
        InlineStructuralQuery(query, ref job);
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
    public void InlineStructuralQuery<T>(Query query, ref T iForEach) where T : struct, IForEach
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            foreach (var entityIndex in chunk.Rows())
            {
                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                iForEach.Update(entity);
            }
        }
    }

    private readonly struct StructuralForEachJob : IForEach
    {
        private readonly ForEach _forEach;

        public StructuralForEachJob(ForEach forEach)
        {
            _forEach = forEach;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity)
        {
            _forEach(entity);
        }
    }
}
