using ArcCreate.Logistics;
using ArcCreate.Processing;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Drains;

public sealed class ItemDrainBlock : FluidMachineBlock
{
    private const double Top = 13.0 / 16.0;

    public ItemDrainBlock() : base(AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, Top, 1.0))
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.ItemDrainType.Instantiate();

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return CanUse(player.GetMainHandItem());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!CanUse(held))
            return false;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not ItemDrainBlockEntity drain)
            return true;
        if (held.IsEmpty())
            drain.GiveItem(player);
        else
            HeldFluid.Pour(player, hand, drain.Cell, player.IsCreative());
        return true;
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        if (!level.IsClientSide && !LooseItems.Find(entity).IsEmpty() &&
            level.GetBlockEntity(new BlockPos(entity)) is ItemDrainBlockEntity drain)
            drain.Catch(entity);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is ItemDrainBlockEntity drain)
            drain.DropItem();
        base.OnRemove(level, pos, state);
    }

    private static bool CanUse(ItemInstance held)
    {
        return held.IsEmpty() || EmptiedItem.Of(held) != null;
    }
}
