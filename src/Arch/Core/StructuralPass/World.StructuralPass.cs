namespace Arch.Core;

/// <summary>
///     The structural pass part of the <see cref="World"/>:
///     beginning and ending a <see cref="StructuralPass"/>.
/// </summary>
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

        Archetypes.OnStructuralPassBegan();
        return new StructuralPass(this, archetypes, archetypeCount);
    }

    /// <summary>
    ///     Ends a <see cref="StructuralPass"/>, which closes up the archetypes it iterated.
    /// </summary>
    /// <param name="archetypes">The archetypes the pass iterated.</param>
    /// <param name="archetypeCount">The amount of archetypes in <paramref name="archetypes"/>.</param>
    internal void EndStructuralPass(Archetype[] archetypes, int archetypeCount)
    {
        Archetypes.OnStructuralPassEnded();
        for (var index = 0; index < archetypeCount; index++)
        {
            archetypes[index].EndStructuralPass(EntityInfo);
        }

        ReturnToPool(archetypes);
    }

    /// <summary>
    ///     Checks if a <see cref="StructuralPass"/> is already iterating one of the archetypes.
    /// </summary>
    /// <param name="archetypes">The archetypes to check.</param>
    /// <param name="archetypeCount">The amount of archetypes in <paramref name="archetypes"/>.</param>
    /// <returns>True if one of them is in a pass, otherwise false.</returns>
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

    /// <summary>
    ///     Returns the pooled array a <see cref="StructuralPass"/> iterated, see <see cref="Query.RentMatchingArchetypes"/>.
    /// </summary>
    /// <param name="archetypes">The pooled array.</param>
    private static void ReturnToPool(Archetype[] archetypes)
    {
        System.Buffers.ArrayPool<Archetype>.Shared.Return(archetypes, clearArray: true);
    }
}
