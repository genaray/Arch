
namespace Arch.Core;
public partial class World
{
    /// <summary>
    ///     Calls a <see cref="ForEach{T0}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0}(in QueryDescription, ForEach{T0})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0}"/> delegate.</param>
    public void StructuralQuery<T0>(in QueryDescription description, ForEach<T0> forEach)
    {
        StructuralQuery<T0>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0}(Query, ForEach{T0})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0}"/> delegate.</param>
    public void StructuralQuery<T0>(Query query, ForEach<T0> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0>(StructuralChunk chunk, ForEach<T0> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        
        foreach (var entityIndex in chunk.Rows<T0>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            
            forEach(ref t0Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0}(in QueryDescription, ForEachWithEntity{T0})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0}"/> delegate.</param>
    public void StructuralQuery<T0>(in QueryDescription description, ForEachWithEntity<T0> forEach)
    {
        StructuralQuery<T0>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0}(Query, ForEachWithEntity{T0})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0}"/> delegate.</param>
    public void StructuralQuery<T0>(Query query, ForEachWithEntity<T0> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0>(StructuralChunk chunk, ForEachWithEntity<T0> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        
        foreach (var entityIndex in chunk.Rows<T0>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            
            forEach(entity, ref t0Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1}(in QueryDescription, ForEach{T0, T1})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1}"/> delegate.</param>
    public void StructuralQuery<T0, T1>(in QueryDescription description, ForEach<T0, T1> forEach)
    {
        StructuralQuery<T0, T1>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1}(Query, ForEach{T0, T1})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1}"/> delegate.</param>
    public void StructuralQuery<T0, T1>(Query query, ForEach<T0, T1> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1>(StructuralChunk chunk, ForEach<T0, T1> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1}(in QueryDescription, ForEachWithEntity{T0, T1})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1}"/> delegate.</param>
    public void StructuralQuery<T0, T1>(in QueryDescription description, ForEachWithEntity<T0, T1> forEach)
    {
        StructuralQuery<T0, T1>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1}(Query, ForEachWithEntity{T0, T1})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1}"/> delegate.</param>
    public void StructuralQuery<T0, T1>(Query query, ForEachWithEntity<T0, T1> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1>(StructuralChunk chunk, ForEachWithEntity<T0, T1> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2}(in QueryDescription, ForEach{T0, T1, T2})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2>(in QueryDescription description, ForEach<T0, T1, T2> forEach)
    {
        StructuralQuery<T0, T1, T2>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2}(Query, ForEach{T0, T1, T2})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2>(Query query, ForEach<T0, T1, T2> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2>(StructuralChunk chunk, ForEach<T0, T1, T2> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2}(in QueryDescription, ForEachWithEntity{T0, T1, T2})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2>(in QueryDescription description, ForEachWithEntity<T0, T1, T2> forEach)
    {
        StructuralQuery<T0, T1, T2>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2}(Query, ForEachWithEntity{T0, T1, T2})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2>(Query query, ForEachWithEntity<T0, T1, T2> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3}(in QueryDescription, ForEach{T0, T1, T2, T3})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3>(in QueryDescription description, ForEach<T0, T1, T2, T3> forEach)
    {
        StructuralQuery<T0, T1, T2, T3>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3}(Query, ForEach{T0, T1, T2, T3})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3>(Query query, ForEach<T0, T1, T2, T3> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3>(StructuralChunk chunk, ForEach<T0, T1, T2, T3> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3> forEach)
    {
        StructuralQuery<T0, T1, T2, T3>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3}(Query, ForEachWithEntity{T0, T1, T2, T3})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3>(Query query, ForEachWithEntity<T0, T1, T2, T3> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4}(in QueryDescription, ForEach{T0, T1, T2, T3, T4})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4}(Query, ForEach{T0, T1, T2, T3, T4})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4>(Query query, ForEach<T0, T1, T2, T3, T4> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4>(StructuralChunk chunk, ForEach<T0, T1, T2, T3, T4> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4}(Query, ForEachWithEntity{T0, T1, T2, T3, T4})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3, T4> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5}(Query, ForEach{T0, T1, T2, T3, T4, T5})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(Query query, ForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5>(StructuralChunk chunk, ForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5}(Query, ForEachWithEntity{T0, T1, T2, T3, T4, T5})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3, T4, T5> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6}(Query, ForEach{T0, T1, T2, T3, T4, T5, T6})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6>(StructuralChunk chunk, ForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6}(Query, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7}(Query, ForEach{T0, T1, T2, T3, T4, T5, T6, T7})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7>(StructuralChunk chunk, ForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6, T7>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            ref var t7Component = ref Unsafe.Add(ref t7FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7}(Query, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6, T7>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            ref var t7Component = ref Unsafe.Add(ref t7FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8}(Query, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8>(StructuralChunk chunk, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
        ref var t8FirstElement = ref chunk.Chunk.GetFirst<T8>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6, T7, T8>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            ref var t7Component = ref Unsafe.Add(ref t7FirstElement, entityIndex);
            ref var t8Component = ref Unsafe.Add(ref t8FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8}(Query, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
        ref var t8FirstElement = ref chunk.Chunk.GetFirst<T8>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6, T7, T8>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            ref var t7Component = ref Unsafe.Add(ref t7FirstElement, entityIndex);
            ref var t8Component = ref Unsafe.Add(ref t8FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(Query, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(StructuralChunk chunk, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
        ref var t8FirstElement = ref chunk.Chunk.GetFirst<T8>();
        ref var t9FirstElement = ref chunk.Chunk.GetFirst<T9>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>())
        {
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            ref var t7Component = ref Unsafe.Add(ref t7FirstElement, entityIndex);
            ref var t8Component = ref Unsafe.Add(ref t8FirstElement, entityIndex);
            ref var t9Component = ref Unsafe.Add(ref t9FirstElement, entityIndex);
            
            forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component,ref t9Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description), forEach);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity of a <see cref="Core.Query"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(Query, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies the <see cref="Entity"/>s for which to search.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(chunk, forEach);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose, see <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(Query, ref T)"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void ForEachStructuralChunk<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(StructuralChunk chunk, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
        ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
        ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
        ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
        ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
        ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
        ref var t8FirstElement = ref chunk.Chunk.GetFirst<T8>();
        ref var t9FirstElement = ref chunk.Chunk.GetFirst<T9>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
            ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
            ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
            ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
            ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
            ref var t7Component = ref Unsafe.Add(ref t7FirstElement, entityIndex);
            ref var t8Component = ref Unsafe.Add(ref t8FirstElement, entityIndex);
            ref var t9Component = ref Unsafe.Add(ref t9FirstElement, entityIndex);
            
            forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component,ref t9Component);
        }
    }

}
