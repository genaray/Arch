
namespace Arch.Core;
public partial class World
{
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component,ref t1Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
                ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
            ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
                ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
                ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
            ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
            ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
                ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
                ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
                ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t4Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
            ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
            ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
            ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
                ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
                ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
                ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
                ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t4Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t5Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
            ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
            ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
            ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
            ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

                var entity = Unsafe.Add(ref entityFirstElement, entityIndex);
                ref var t0Component = ref Unsafe.Add(ref t0FirstElement, entityIndex);
                ref var t1Component = ref Unsafe.Add(ref t1FirstElement, entityIndex);
                ref var t2Component = ref Unsafe.Add(ref t2FirstElement, entityIndex);
                ref var t3Component = ref Unsafe.Add(ref t3FirstElement, entityIndex);
                ref var t4Component = ref Unsafe.Add(ref t4FirstElement, entityIndex);
                ref var t5Component = ref Unsafe.Add(ref t5FirstElement, entityIndex);
                ref var t6Component = ref Unsafe.Add(ref t6FirstElement, entityIndex);
                
                iForEach.Update(entity, ref t0Component,ref t1Component,ref t2Component,ref t3Component,ref t4Component,ref t5Component,ref t6Component);

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t4Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t5Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t6Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
            ref var entityFirstElement = ref chunk.Chunk.Entity(0);
            ref var t0FirstElement = ref chunk.Chunk.GetFirst<T0>();
            ref var t1FirstElement = ref chunk.Chunk.GetFirst<T1>();
            ref var t2FirstElement = ref chunk.Chunk.GetFirst<T2>();
            ref var t3FirstElement = ref chunk.Chunk.GetFirst<T3>();
            ref var t4FirstElement = ref chunk.Chunk.GetFirst<T4>();
            ref var t5FirstElement = ref chunk.Chunk.GetFirst<T5>();
            ref var t6FirstElement = ref chunk.Chunk.GetFirst<T6>();
            ref var t7FirstElement = ref chunk.Chunk.GetFirst<T7>();
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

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

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t4Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t5Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t6Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t7Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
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
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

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

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t4Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t5Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t6Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t7Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t8Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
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
            var archetype = chunk.Archetype;
            var tombstonesHandled = archetype.TombstoneCount;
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
            
            // The rows are walked by hand and not with chunk.Rows: that enumerator reads the tombstone count again for every row,
            // which is measurably slower for small jobs. Rows that were removed are only looked up once the archetype has any.
            for (var entityIndex = (nint)chunk.RowCount - 1; entityIndex >= 0; entityIndex--)
            {
                if (tombstonesHandled != 0 && archetype.IsTombstone(chunk.Index, (int)entityIndex))
                {
                    continue;
                }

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

                // Only look at the entity again if something was removed, that is rare and costs nothing otherwise.
                if (archetype.TombstoneCount != tombstonesHandled)
                {
                    tombstonesHandled = archetype.TombstoneCount;
                    if (TryGetNewLocation(in chunk, (int)entityIndex, out var newArchetype, out var newSlot))
                    {
                        ref var newChunk = ref newArchetype.GetChunk(newSlot.ChunkIndex);
                        CarryOver(ref t0Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t1Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t2Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t3Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t4Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t5Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t6Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t7Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t8Component, ref newChunk, newSlot.Index);
                        CarryOver(ref t9Component, ref newChunk, newSlot.Index);
                        
                    }
                }
            }
        }
    }

}
