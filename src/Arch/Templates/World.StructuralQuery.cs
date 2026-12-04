
namespace Arch.Core;
public partial class World
{
    /// <summary>
    ///     Calls a <see cref="ForEach{T0}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0}(in QueryDescription, ForEach{T0})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0>(in QueryDescription description, ForEach<T0> forEach)
    {
        StructuralQuery<T0>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0}(in QueryDescription, ForEach{T0})"/>
    public void StructuralQuery<T0>(Query query, ForEach<T0> forEach)
    {
        var job = new StructuralForEachJob<T0>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0>, T0>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0}(in QueryDescription, ForEachWithEntity{T0})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0>(in QueryDescription description, ForEachWithEntity<T0> forEach)
    {
        StructuralQuery<T0>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0}(in QueryDescription, ForEachWithEntity{T0})"/>
    public void StructuralQuery<T0>(Query query, ForEachWithEntity<T0> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0>, T0>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0}(Query, ref T)"/> run a <see cref="ForEach{T0}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0> : IForEach<T0>
    {
        private readonly ForEach<T0> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component)
        {
            _forEach(ref t0Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0> : IForEachWithEntity<T0>
    {
        private readonly ForEachWithEntity<T0> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component)
        {
            _forEach(entity, ref t0Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1}(in QueryDescription, ForEach{T0, T1})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1>(in QueryDescription description, ForEach<T0, T1> forEach)
    {
        StructuralQuery<T0, T1>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1}(in QueryDescription, ForEach{T0, T1})"/>
    public void StructuralQuery<T0, T1>(Query query, ForEach<T0, T1> forEach)
    {
        var job = new StructuralForEachJob<T0, T1>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1>, T0, T1>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1}(in QueryDescription, ForEachWithEntity{T0, T1})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1>(in QueryDescription description, ForEachWithEntity<T0, T1> forEach)
    {
        StructuralQuery<T0, T1>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1}(in QueryDescription, ForEachWithEntity{T0, T1})"/>
    public void StructuralQuery<T0, T1>(Query query, ForEachWithEntity<T0, T1> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1>, T0, T1>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1}(Query, ref T)"/> run a <see cref="ForEach{T0, T1}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1> : IForEach<T0, T1>
    {
        private readonly ForEach<T0, T1> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component)
        {
            _forEach(ref t0Component,ref t1Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1> : IForEachWithEntity<T0, T1>
    {
        private readonly ForEachWithEntity<T0, T1> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component)
        {
            _forEach(entity, ref t0Component,ref t1Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2}(in QueryDescription, ForEach{T0, T1, T2})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2>(in QueryDescription description, ForEach<T0, T1, T2> forEach)
    {
        StructuralQuery<T0, T1, T2>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2}(in QueryDescription, ForEach{T0, T1, T2})"/>
    public void StructuralQuery<T0, T1, T2>(Query query, ForEach<T0, T1, T2> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2>, T0, T1, T2>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2}(in QueryDescription, ForEachWithEntity{T0, T1, T2})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2>(in QueryDescription description, ForEachWithEntity<T0, T1, T2> forEach)
    {
        StructuralQuery<T0, T1, T2>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2}(in QueryDescription, ForEachWithEntity{T0, T1, T2})"/>
    public void StructuralQuery<T0, T1, T2>(Query query, ForEachWithEntity<T0, T1, T2> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2>, T0, T1, T2>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2> : IForEach<T0, T1, T2>
    {
        private readonly ForEach<T0, T1, T2> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2> : IForEachWithEntity<T0, T1, T2>
    {
        private readonly ForEachWithEntity<T0, T1, T2> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3}(in QueryDescription, ForEach{T0, T1, T2, T3})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3>(in QueryDescription description, ForEach<T0, T1, T2, T3> forEach)
    {
        StructuralQuery<T0, T1, T2, T3>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3}(in QueryDescription, ForEach{T0, T1, T2, T3})"/>
    public void StructuralQuery<T0, T1, T2, T3>(Query query, ForEach<T0, T1, T2, T3> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3>, T0, T1, T2, T3>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3> forEach)
    {
        StructuralQuery<T0, T1, T2, T3>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3})"/>
    public void StructuralQuery<T0, T1, T2, T3>(Query query, ForEachWithEntity<T0, T1, T2, T3> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3>, T0, T1, T2, T3>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3> : IForEach<T0, T1, T2, T3>
    {
        private readonly ForEach<T0, T1, T2, T3> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3> : IForEachWithEntity<T0, T1, T2, T3>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4}(in QueryDescription, ForEach{T0, T1, T2, T3, T4})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4}(in QueryDescription, ForEach{T0, T1, T2, T3, T4})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4>(Query query, ForEach<T0, T1, T2, T3, T4> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3, T4>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3, T4>, T0, T1, T2, T3, T4>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3, T4>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3, T4>, T0, T1, T2, T3, T4>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3, T4}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3, T4}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3, T4> : IForEach<T0, T1, T2, T3, T4>
    {
        private readonly ForEach<T0, T1, T2, T3, T4> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3, T4}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3, T4> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3, T4> : IForEachWithEntity<T0, T1, T2, T3, T4>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3, T4> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3, T4> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(Query query, ForEach<T0, T1, T2, T3, T4, T5> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3, T4, T5>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3, T4, T5>, T0, T1, T2, T3, T4, T5>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5>, T0, T1, T2, T3, T4, T5>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3, T4, T5> : IForEach<T0, T1, T2, T3, T4, T5>
    {
        private readonly ForEach<T0, T1, T2, T3, T4, T5> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3, T4, T5> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5> : IForEachWithEntity<T0, T1, T2, T3, T4, T5>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3, T4, T5> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3, T4, T5> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6>, T0, T1, T2, T3, T4, T5, T6>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6>, T0, T1, T2, T3, T4, T5, T6>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6> : IForEach<T0, T1, T2, T3, T4, T5, T6>
    {
        private readonly ForEach<T0, T1, T2, T3, T4, T5, T6> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3, T4, T5, T6> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6> : IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7>, T0, T1, T2, T3, T4, T5, T6, T7>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6, T7}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7>, T0, T1, T2, T3, T4, T5, T6, T7>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6, T7}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7> : IForEach<T0, T1, T2, T3, T4, T5, T6, T7>
    {
        private readonly ForEach<T0, T1, T2, T3, T4, T5, T6, T7> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6, T7}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component,ref T7 t7Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6, T7}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7> : IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6, T7}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component,ref T7 t7Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7, T8>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7, T8>, T0, T1, T2, T3, T4, T5, T6, T7, T8>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6, T7, T8}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7, T8>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7, T8>, T0, T1, T2, T3, T4, T5, T6, T7, T8>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7, T8> : IForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8>
    {
        private readonly ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component,ref T7 t7Component,ref T8 t8Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7, T8> : IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component,ref T7 t7Component,ref T8 t8Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component);
        }
    }

    /// <summary>
    ///     Calls a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query, ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        var job = new StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(forEach);
        InlineStructuralQuery<StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(query, ref job);
    }

    /// <summary>
    ///     Calls a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> for every entity that matches the <see cref="QueryDescription"/>.
    ///     Unlike <see cref="Query{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/> the delegate may add, remove and destroy any entities, see <see cref="StructuralPass"/>.
    /// </summary>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(in QueryDescription description, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query(in description), forEach);
    }

    /// <inheritdoc cref="StructuralQuery{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(in QueryDescription, ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9})"/>
    public void StructuralQuery<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(Query query, ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
    {
        var job = new StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(forEach);
        InlineStructuralEntityQuery<StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(query, ref job);
    }

    /// <summary>
    ///     The <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> struct
    ///     lets <see cref="InlineStructuralQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(Query, ref T)"/> run a <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachJob<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> : IForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    {
        private readonly ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachJob{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEach{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate to call.</param>
        public StructuralForEachJob(ForEach<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component,ref T7 t7Component,ref T8 t8Component,ref T9 t9Component)
        {
            _forEach(ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component,ref t9Component);
        }
    }

    /// <summary>
    ///     The <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> struct
    ///     lets <see cref="InlineStructuralEntityQuery{T, T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}(Query, ref T)"/> run a <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate.
    /// </summary>
    private readonly struct StructuralForEachWithEntityJob<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> : IForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>
    {
        private readonly ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> _forEach;

        /// <summary>
        ///     Initializes a new instance of the <see cref="StructuralForEachWithEntityJob{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> struct.
        /// </summary>
        /// <param name="forEach">The <see cref="ForEachWithEntity{T0, T1, T2, T3, T4, T5, T6, T7, T8, T9}"/> delegate to call.</param>
        public StructuralForEachWithEntityJob(ForEachWithEntity<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9> forEach)
        {
            _forEach = forEach;
        }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Update(Entity entity, ref T0 t0Component,ref T1 t1Component,ref T2 t2Component,ref T3 t3Component,ref T4 t4Component,ref T5 t5Component,ref T6 t6Component,ref T7 t7Component,ref T8 t8Component,ref T9 t9Component)
        {
            _forEach(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component,ref t7Component,ref t8Component,ref t9Component);
        }
    }

}
