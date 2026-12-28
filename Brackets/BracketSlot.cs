using Arc.Api.BlockEntities;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Brackets;

internal sealed class BracketSlot
{
    private const string BracketTag = "Bracket";

    internal BlockState State { get; private set; }

    internal static BracketSlot Find(LevelSource level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock() is IBracketable && level.GetBlockEntity(pos) is IBracketed bracketed
            ? bracketed.Bracket
            : null;
    }

    internal static bool IsBraced(LevelSource level, BlockPos pos) => Find(level, pos)?.State != null;

    internal static bool Detach(Level level, BlockPos pos, Player player)
    {
        if (Find(level, pos) is not { State: { } removed } slot)
            return false;
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(removed));
        slot.Put(level, pos, null);
        if (!player.Abilities.Instabuild)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(removed.GetBlock()));
        return true;
    }

    internal static void Drop(Level level, BlockPos pos)
    {
        if (level.IsClientSide || (level.GetBlockEntity(pos) as IBracketed)?.Bracket is not { State: { } removed } slot)
            return;
        level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, Block.GetStateId(removed));
        slot.State = null;
        Block.PopResource(level, pos, new ItemInstance(removed.GetBlock()));
    }

    internal void Put(Level level, BlockPos pos, BlockState bracket)
    {
        State = bracket;
        BlockEntity entity = level.GetBlockEntity(pos);
        level.BlockEntityChanged(pos, entity);
        ((IBlockEntityClientSerializable)entity).Sync();
        level.UpdateNeighborsAt(pos, level.GetBlockState(pos).GetBlock(), false);
    }

    internal void Load(CompoundTag tag)
    {
        BlockState saved = tag.Contains(BracketTag) ? NbtUtils.ReadBlockState(tag.GetCompound(BracketTag)) : null;
        State = saved?.GetBlock() is BracketBlock ? saved : null;
    }

    internal void Save(CompoundTag tag)
    {
        if (State != null)
            tag.Put(BracketTag, NbtUtils.WriteBlockState(State));
    }
}
