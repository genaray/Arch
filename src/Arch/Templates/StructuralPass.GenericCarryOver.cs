
namespace Arch.Core;

public readonly ref partial struct StructuralPass
{
    /// <summary>
    ///     Carries the last values of the components <c>T0</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3, T4</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3, T4>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        if (newChunk.Has<T4>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T4>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3, T4, T5</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3, T4, T5>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        if (newChunk.Has<T4>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T4>(row));
        }
        if (newChunk.Has<T5>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T5>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3, T4, T5, T6</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3, T4, T5, T6>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        if (newChunk.Has<T4>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T4>(row));
        }
        if (newChunk.Has<T5>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T5>(row));
        }
        if (newChunk.Has<T6>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T6>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3, T4, T5, T6, T7</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3, T4, T5, T6, T7>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        if (newChunk.Has<T4>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T4>(row));
        }
        if (newChunk.Has<T5>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T5>(row));
        }
        if (newChunk.Has<T6>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T6>(row));
        }
        if (newChunk.Has<T7>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T7>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3, T4, T5, T6, T7, T8</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3, T4, T5, T6, T7, T8>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        if (newChunk.Has<T4>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T4>(row));
        }
        if (newChunk.Has<T5>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T5>(row));
        }
        if (newChunk.Has<T6>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T6>(row));
        }
        if (newChunk.Has<T7>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T7>(row));
        }
        if (newChunk.Has<T8>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T8>(row));
        }
        
    }

    /// <summary>
    ///     Carries the last values of the components <c>T0, T1, T2, T3, T4, T5, T6, T7, T8, T9</c> of a visited row over into the row of its entity, if the loop moved that entity.
    ///     The values are read from the visited row, so the loop does not have to hold any references.
    /// </summary>
    /// <param name="world">The <see cref="World"/> of the pass.</param>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the visited row.</param>
    /// <param name="row">The visited row.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void CarryOver<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(World world, in StructuralChunk chunk, nint row)
    {
        ref var entityData = ref FindMovedEntity(world, in chunk, row, out var found);
        if (!found)
        {
            return;
        }

        ref var visitedChunk = ref chunk.Chunk;
        ref var newChunk = ref world.Archetypes.GetById(entityData.ArchetypeId).GetChunk(entityData.Slot.ChunkIndex);
        var newRow = entityData.Slot.Index;
        if (newChunk.Has<T0>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T0>(row));
        }
        if (newChunk.Has<T1>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T1>(row));
        }
        if (newChunk.Has<T2>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T2>(row));
        }
        if (newChunk.Has<T3>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T3>(row));
        }
        if (newChunk.Has<T4>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T4>(row));
        }
        if (newChunk.Has<T5>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T5>(row));
        }
        if (newChunk.Has<T6>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T6>(row));
        }
        if (newChunk.Has<T7>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T7>(row));
        }
        if (newChunk.Has<T8>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T8>(row));
        }
        if (newChunk.Has<T9>())
        {
            newChunk.Copy(newRow, in visitedChunk.Get<T9>(row));
        }
        
    }

}
