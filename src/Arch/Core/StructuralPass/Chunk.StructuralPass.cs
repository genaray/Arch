using CommunityToolkit.HighPerformance;
using System.Diagnostics.Contracts;

namespace Arch.Core;

/// <summary>
///     The structural pass part of the <see cref="Chunk"/>.
///     While a <see cref="StructuralPass"/> iterates a chunk, the rows of removed entities are kept as tombstones, see <see cref="EntityTombstone"/>.
/// </summary>
public partial struct Chunk
{
    /// <summary>
    ///     Checks if the entity of a row was removed during a <see cref="StructuralPass"/>.
    /// </summary>
    /// <param name="row">The row inside the <see cref="Chunk"/>.</param>
    /// <returns>True if the row is a tombstone, otherwise false.</returns>
    [Pure]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal bool IsTombstone(nint row)
    {
        return EntityTombstone.IsMarked(in Entity(row));
    }

    /// <summary>
    ///     Finds the entity that left a tombstone row, which tells where it went.
    /// </summary>
    /// <param name="row">The row inside the <see cref="Chunk"/>.</param>
    /// <param name="entity">The <see cref="Arch.Core.Entity"/> that left the row, if it is a tombstone.</param>
    /// <returns>True if the row is a tombstone, otherwise false.</returns>
    [Pure]
    internal bool TryGetRemovedEntity(nint row, out Entity entity)
    {
        ref var stored = ref Entity(row);
        if (!EntityTombstone.IsMarked(in stored))
        {
            entity = default;
            return false;
        }

        entity = EntityTombstone.Restore(in stored);
        return true;
    }

    /// <summary>
    ///     Copies the components of the given types from a row of a source <see cref="Chunk"/> into a row of a destination <see cref="Chunk"/>.
    ///     Types that one of the two chunks does not have are skipped.
    /// </summary>
    /// <param name="source">The source <see cref="Chunk"/>.</param>
    /// <param name="row">The row inside the source <see cref="Chunk"/>.</param>
    /// <param name="destination">The destination <see cref="Chunk"/>.</param>
    /// <param name="destinationRow">The row inside the destination <see cref="Chunk"/>.</param>
    /// <param name="types">The <see cref="ComponentType"/>s to copy.</param>
    internal static void CopyComponents(ref Chunk source, nint row, ref Chunk destination, int destinationRow, ReadOnlySpan<ComponentType> types)
    {
        foreach (var type in types)
        {
            if (!source.TryIndex(type.Id, out var sourceArrayIndex) || !destination.TryIndex(type.Id, out var destinationArrayIndex))
            {
                continue;
            }

            var sourceArray = source.Components.DangerousGetReferenceAt(sourceArrayIndex);
            var destinationArray = destination.Components.DangerousGetReferenceAt(destinationArrayIndex);
            source._ops.DangerousGetReferenceAt(sourceArrayIndex).Copy(sourceArray, (int)row, destinationArray, destinationRow);
        }
    }
}
