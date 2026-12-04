
namespace Arch.Core;
public partial class World
{
    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0>(in QueryDescription description) where T : struct, IForEachWithEntity<T0>
    {
        InlineStructuralEntityQuery<T, T0>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0>(Query query) where T : struct, IForEachWithEntity<T0>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0>
    {
        InlineStructuralEntityQuery<T, T0>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0>
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        
        foreach (var entityIndex in chunk.Rows<T0>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            
            iForEach.Update(entity, ref t0Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1>
    {
        InlineStructuralEntityQuery<T, T0, T1>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1>(Query query) where T : struct, IForEachWithEntity<T0, T1>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1>
    {
        InlineStructuralEntityQuery<T, T0, T1>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1>
    {
        ref var entityFirstElement = ref chunk.Chunk.Entity(0);
        ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
        ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
        
        foreach (var entityIndex in chunk.Rows<T0, T1>())
        {
            var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
            ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
            ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
            
            iForEach.Update(entity, ref t0Component,ref t1Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3, T4}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3, T4}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3, T4}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6, T7>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6, T7>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6, T7, T8>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component);
        }
    }

    /// <summary>
    ///     Calls a new <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description));
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    {
        var iForEach = new T();
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(query, ref iForEach);
    }

    /// <summary>
    ///     Calls an <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="InlineEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ref T)"/> the job may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    {
        InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description), ref iForEach);
    }

    /// <inheritdoc cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ref T)"/>
    public void InlineStructuralEntityQuery<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    {
        using var pass = BeginStructuralPass(query);
        foreach (var chunk in pass.Chunks)
        {
            InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(chunk, ref iForEach);
        }
    }

    /// <summary>
    ///     Calls the <see cref="IForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every row of a <see cref="StructuralChunk"/> that was not removed.
    ///     The loop over the rows is kept in its own method on purpose. Inlined into the method that owns the <see cref="StructuralPass"/>,
    ///     which has a try-finally block, the JIT kept the loop's variables on the stack and the queries were up to 40 percent slower in the benchmarks.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/>.</param>
    /// <param name="iForEach">The struct instance of the generic type being invoked.</param>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void InlineStructuralEntityChunk<T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(StructuralChunk chunk, ref T iForEach) where T : struct, IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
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
            
            iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component,ref t9Component);
        }
    }

}
