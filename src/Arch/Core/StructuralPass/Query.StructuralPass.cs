namespace Arch.Core;

public partial class Query
{
    /// <summary>
    ///     Copies the archetypes this query matches right now into a pooled array.
    ///     A <see cref="StructuralPass"/> iterates this copy, so archetypes created or matched during the pass do not change what it visits.
    ///     The array must be returned to <see cref="System.Buffers.ArrayPool{T}.Shared"/>.
    /// </summary>
    /// <param name="count">The amount of archetypes in the array.</param>
    /// <returns>The pooled array, it can be longer than <paramref name="count"/>.</returns>
    internal Archetype[] RentMatchingArchetypes(out int count)
    {
        Match();

        var matching = _matchingArchetypes.AsSpan();
        var rented = System.Buffers.ArrayPool<Archetype>.Shared.Rent(matching.Length);
        matching.CopyTo(rented);

        count = matching.Length;
        return rented;
    }

    /// <summary>
    ///     Rows removed during a <see cref="StructuralPass"/> stay in their archetype until the pass ends,
    ///     so anything that iterates the same archetypes meanwhile, a query or a bulk operation, would see removed entities.
    ///     Reading the counter is all it costs while no pass is running, the archetypes are only looked at if there is one.
    /// </summary>
    /// <exception cref="InvalidOperationException">An archetype this query matches is iterated by a <see cref="StructuralPass"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void ThrowIfAnyArchetypeIsInStructuralPass()
    {
        if (_allArchetypes.HasRunningStructuralPass)
        {
            ThrowIfAnyMatchingArchetypeIsInStructuralPass();
        }
    }

    /// <summary>
    ///     Looks at every archetype this query matches and throws if one of them is iterated by a <see cref="StructuralPass"/>.
    ///     Only called if any pass is running at all, see <see cref="ThrowIfAnyArchetypeIsInStructuralPass"/>.
    /// </summary>
    /// <exception cref="InvalidOperationException">An archetype this query matches is iterated by a <see cref="StructuralPass"/>.</exception>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private void ThrowIfAnyMatchingArchetypeIsInStructuralPass()
    {
        foreach (var archetype in _matchingArchetypes.AsSpan())
        {
            if (archetype.IsInStructuralPass)
            {
                throw new InvalidOperationException(
                    "A structural pass is running over an archetype this query matches. " +
                    "Queries and bulk operations over the same archetypes are not possible until it ends, because the entities it removed are still in them. " +
                    "Use the structural pass itself, run the operation afterwards or record it in a CommandBuffer.");
            }
        }
    }
}
