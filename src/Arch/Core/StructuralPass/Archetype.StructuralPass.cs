namespace Arch.Core;

/// <summary>
///     The structural pass part of the <see cref="Archetype"/>.
///     Usually an <see cref="Arch.Core.Entity"/> that leaves an archetype is swap removed, the last entity of the archetype takes its place.
///     While a <see cref="StructuralPass"/> iterates the archetype that would shift entities the pass has not reached yet,
///     so removed rows are only marked as tombstones instead and the archetype is closed up once the pass ends.
/// </summary>
public sealed partial class Archetype
{
    private readonly List<Slot> _tombstones = new();

    /// <summary>
    ///     If a <see cref="StructuralPass"/> is currently iterating this archetype.
    /// </summary>
    internal bool IsInStructuralPass { get; private set; }

    /// <summary>
    ///     The index of the last <see cref="Chunk"/> in use when the pass began, the pass visits no chunks after it.
    /// </summary>
    internal int PassLastChunkIndex { get; private set; }

    /// <summary>
    ///     The amount of rows the last <see cref="Chunk"/> had when the pass began, entities added during the pass are not visited.
    /// </summary>
    internal int PassLastChunkRowCount { get; private set; }

    /// <summary>
    ///     The amount of rows removed since the pass began, which are not closed up yet.
    ///     A plain counter instead of the count of the list, because the loops of a pass read it for every row.
    /// </summary>
    internal int TombstoneCount { get; private set; }

    /// <summary>
    ///     Starts a <see cref="StructuralPass"/> over this archetype.
    /// </summary>
    internal void BeginStructuralPass()
    {
        Debug.Assert(!IsInStructuralPass, "Structural passes over the same archetype can not be nested.");

        IsInStructuralPass = true;
        PassLastChunkIndex = Count;
        PassLastChunkRowCount = CurrentChunk.Count;
    }

    /// <summary>
    ///     Ends the <see cref="StructuralPass"/> and closes up the rows that were removed during it.
    /// </summary>
    /// <param name="entityInfo">The <see cref="EntityInfoStorage"/> that knows where the entities of this archetype are.</param>
    internal void EndStructuralPass(EntityInfoStorage entityInfo)
    {
        IsInStructuralPass = false;
        CloseTombstones(entityInfo);
    }

    /// <summary>
    ///     Returns how many rows of a <see cref="Chunk"/> the pass has to visit.
    /// </summary>
    /// <param name="chunkIndex">The index of the <see cref="Chunk"/>.</param>
    /// <returns>The amount of rows, including removed ones.</returns>
    internal int RowsToVisitIn(int chunkIndex)
    {
        return chunkIndex == PassLastChunkIndex ? PassLastChunkRowCount : GetChunk(chunkIndex).Count;
    }

    /// <summary>
    ///     Checks if a row was removed during the pass.
    /// </summary>
    /// <param name="chunkIndex">The index of the <see cref="Chunk"/>.</param>
    /// <param name="row">The row inside the <see cref="Chunk"/>.</param>
    /// <returns>True if the row is a tombstone, otherwise false.</returns>
    internal bool IsTombstone(int chunkIndex, int row)
    {
        return EntityTombstone.IsMarked(GetChunk(chunkIndex).Entity(row));
    }

    /// <summary>
    ///     Marks a row as removed instead of swap removing it, its data stays intact until the pass ends.
    ///     <see cref="Remove"/> forwards to this method while a <see cref="StructuralPass"/> is running.
    /// </summary>
    /// <param name="slot">The <see cref="Slot"/> of the row.</param>
    /// <param name="removedEntityId">
    ///     The id of the removed <see cref="Arch.Core.Entity"/>.
    ///     <see cref="Remove"/> usually reports the entity that took its place, its callers update that entity and then overwrite or delete the data of the removed one.
    ///     Reporting the removed entity itself keeps them correct without a change.
    /// </param>
    private void RemoveWithTombstone(Slot slot, out int removedEntityId)
    {
        ref var entity = ref GetChunk(slot.ChunkIndex).Entity(slot.Index);
        removedEntityId = entity.Id;

        entity = EntityTombstone.Mark(in entity);
        _tombstones.Add(slot);
        TombstoneCount++;
        EntityCount--;
    }

    /// <summary>
    ///     Closes up the archetype: tombstones at its end are cut off, all others are filled with the last entity.
    /// </summary>
    private void CloseTombstones(EntityInfoStorage entityInfo)
    {
        foreach (var tombstone in _tombstones)
        {
            TrimTrailingTombstones();

            // A tombstone that is no longer inside the used rows was already cut off by the trim.
            if (IsWithinUsedRows(tombstone))
            {
                FillWithLastEntity(tombstone, entityInfo);
            }
        }

        TrimTrailingTombstones();
        _tombstones.Clear();
        TombstoneCount = 0;
    }

    private bool IsWithinUsedRows(Slot slot)
    {
        return slot.ChunkIndex < Count || (slot.ChunkIndex == Count && slot.Index < CurrentChunk.Count);
    }

    /// <summary>
    ///     Cuts off the tombstones at the end of the archetype, so the last row is an alive entity again.
    /// </summary>
    private void TrimTrailingTombstones()
    {
        while (CurrentChunk.Count > 0 && EntityTombstone.IsMarked(CurrentChunk.Entity(CurrentChunk.Count - 1)))
        {
            CurrentChunk.Count--;
            ReleaseLastChunkIfEmpty();
        }
    }

    /// <summary>
    ///     Moves the last entity of the archetype into the row of a tombstone, which makes the row alive again.
    /// </summary>
    private void FillWithLastEntity(Slot tombstone, EntityInfoStorage entityInfo)
    {
        Debug.Assert(EntityTombstone.IsMarked(GetChunk(tombstone.ChunkIndex).Entity(tombstone.Index)), "Only tombstones can be filled.");

        ref var tombstoneChunk = ref GetChunk(tombstone.ChunkIndex);
        var movedEntityId = tombstoneChunk.Transfer(tombstone.Index, ref CurrentChunk);

        entityInfo.Move(movedEntityId, tombstone);
        ReleaseLastChunkIfEmpty();
    }

    private void ReleaseLastChunkIfEmpty()
    {
        if (CurrentChunk.Count == 0 && Count > 0)
        {
            Count--;
        }
    }
}
