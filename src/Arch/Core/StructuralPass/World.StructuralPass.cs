namespace Arch.Core;

public partial class World
{
    /// <summary>
    ///     Begins a <see cref="StructuralPass"/> over all entities that match a <see cref="QueryDescription"/>.
    ///     The pass must be disposed to close up the iterated archetypes, ideally with a using statement.
    /// </summary>
    /// <param name="description">The <see cref="QueryDescription"/> which specifies which entities are visited.</param>
    /// <returns>The <see cref="StructuralPass"/>.</returns>
    /// <exception cref="InvalidOperationException">Another pass is already iterating one of the archetypes.</exception>
    public StructuralPass BeginStructuralPass(in QueryDescription description)
    {
        return BeginStructuralPass(Query(in description));
    }

    /// <summary>
    ///     Begins a <see cref="StructuralPass"/> over all entities that match a <see cref="Core.Query"/>.
    ///     Skips the lookup of the <see cref="Core.Query"/>, which is useful if it is used often and kept.
    /// </summary>
    /// <param name="query">The <see cref="Core.Query"/> from <see cref="Query(in QueryDescription)"/> which specifies which entities are visited.</param>
    /// <returns>The <see cref="StructuralPass"/>.</returns>
    /// <exception cref="InvalidOperationException">Another pass is already iterating one of the archetypes.</exception>
    public StructuralPass BeginStructuralPass(Query query)
    {
        var archetypes = query.RentMatchingArchetypes(out var archetypeCount);

        if (IsAnyInStructuralPass(archetypes, archetypeCount))
        {
            ReturnToPool(archetypes);
            throw new InvalidOperationException("A structural pass is already running over one of the archetypes of this query, structural passes can not be nested over the same archetypes.");
        }

        for (var index = 0; index < archetypeCount; index++)
        {
            archetypes[index].BeginStructuralPass();
        }

        Archetypes.RunningStructuralPasses++;
        return new StructuralPass(this, archetypes, archetypeCount);
    }

    /// <summary>
    ///     Ends a <see cref="StructuralPass"/>, which closes up the archetypes it iterated.
    /// </summary>
    internal void EndStructuralPass(Archetype[] archetypes, int archetypeCount)
    {
        Archetypes.RunningStructuralPasses--;
        for (var index = 0; index < archetypeCount; index++)
        {
            archetypes[index].EndStructuralPass(EntityInfo);
        }

        ReturnToPool(archetypes);
    }

    /// <summary>
    ///     Finds where an <see cref="Entity"/> went that was removed from its row during a <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="chunk">The <see cref="StructuralChunk"/> of the removed row.</param>
    /// <param name="row">The removed row.</param>
    /// <param name="destination">The <see cref="Archetype"/> the entity is in now.</param>
    /// <param name="slot">The <see cref="Slot"/> of the entity in <paramref name="destination"/>.</param>
    /// <returns>True if the row was removed and its entity still exists, false if it was not removed or destroyed.</returns>
    internal bool TryGetNewLocation(in StructuralChunk chunk, int row, out Archetype destination, out Slot slot)
    {
        var marker = chunk.Chunk.Entity(row);
        if (!EntityTombstone.IsMarked(in marker))
        {
            destination = null!;
            slot = default;
            return false;
        }

        var entity = EntityTombstone.Restore(in marker);
        if (!IsAlive(entity))
        {
            destination = null!;
            slot = default;
            return false;
        }

        ref var entityData = ref EntityInfo.GetEntityData(entity.Id);
        destination = Archetypes.GetById(entityData.ArchetypeId);
        slot = entityData.Slot;
        return true;
    }

    /// <summary>
    ///     Writes the last value of a component a job held a reference to into the new row of the entity it visited.
    ///     Components the entity does not have anymore are skipped.
    /// </summary>
    private static void CarryOver<T>(ref T value, ref Chunk destination, int row)
    {
        if (destination.Has<T>())
        {
            destination.Get<T>(row) = value;
        }
    }

    private static bool IsAnyInStructuralPass(Archetype[] archetypes, int archetypeCount)
    {
        for (var index = 0; index < archetypeCount; index++)
        {
            if (archetypes[index].IsInStructuralPass)
            {
                return true;
            }
        }

        return false;
    }

    private static void ReturnToPool(Archetype[] archetypes)
    {
        System.Buffers.ArrayPool<Archetype>.Shared.Return(archetypes, clearArray: true);
    }
}
