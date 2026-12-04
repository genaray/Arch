namespace Arch.Core;

/// <summary>
///     The <see cref="EntityTombstone"/> class
///     marks a row of an <see cref="Archetype"/> as removed while a <see cref="StructuralPass"/> is running.
///     A marked <see cref="Entity"/> keeps the data of its row, so the job that is visiting it can still read and write its components,
///     and it can be restored to the entity that left, which tells where that entity went.
/// </summary>
internal static class EntityTombstone
{
    /// <summary>
    ///     Checks if a row was marked as removed.
    ///     Alive entities always have a non negative id, marking flips it to a negative one.
    /// </summary>
    /// <remarks>
    ///     <see cref="Entity.Null"/> has the id -1, which is also what the entity with the id 0 turns into when it is marked.
    ///     That is no conflict, because a row never holds <see cref="Entity.Null"/>, but it is why this method must only be used on rows.
    /// </remarks>
    /// <param name="entity">The <see cref="Entity"/> stored in the row.</param>
    /// <returns>True if the row was removed during a <see cref="StructuralPass"/>, otherwise false.</returns>
    public static bool IsMarked(in Entity entity)
    {
        return entity.Id < 0;
    }

    /// <summary>
    ///     Marks the row of an <see cref="Entity"/> as removed.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/> that leaves its row.</param>
    /// <returns>The marker to store in its row.</returns>
    public static Entity Mark(in Entity entity)
    {
        Debug.Assert(!IsMarked(in entity), "The row is already marked as removed.");
        return FlipId(in entity);
    }

    /// <summary>
    ///     Restores the <see cref="Entity"/> that left a marked row.
    /// </summary>
    /// <param name="marked">The marker stored in the row.</param>
    /// <returns>The <see cref="Entity"/> that left.</returns>
    public static Entity Restore(in Entity marked)
    {
        Debug.Assert(IsMarked(in marked), "Only marked rows can be restored.");
        return FlipId(in marked);
    }

    /// <summary>
    ///     Flips the id of an <see cref="Entity"/> between its alive and its marked form, flipping twice gives the original.
    ///     The bitwise complement is used because it maps non negative ids to negative ones and back, without losing any id.
    /// </summary>
    /// <param name="entity">The <see cref="Entity"/>.</param>
    /// <returns>The <see cref="Entity"/> with the flipped id.</returns>
    private static Entity FlipId(in Entity entity)
    {
#if PURE_ECS
        return new Entity(~entity.Id, 0, entity.Version);
#else
        return new Entity(~entity.Id, entity.WorldId, entity.Version);
#endif
    }
}
