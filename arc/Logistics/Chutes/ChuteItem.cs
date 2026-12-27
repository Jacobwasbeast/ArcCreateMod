using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Chutes;

public sealed class ChuteItem : BlockItem
{
    public ChuteItem(ChuteBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (direction.Axis == DirectionAxis.Y || player.IsSneaking() ||
            BaseChuteBlock.FindFacing(level.GetBlockState(pos)) == null)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        BlockPos place = pos.Relative(direction).Above();
        BlockState there = level.GetBlockState(place);
        if (there.GetBlock().MayReplaceWithPlace(level, place))
            return base.UseOn(player, level, place, hand, direction, hitX, hitY, hitZ, simulate);
        if (there.GetBlock() is not ChuteBlock || there.GetValue(ChuteBlock.Facing) != Direction.Down)
            return InteractionResult.Fail;
        if (!simulate && !level.IsClientSide)
            ChuteLinks.SetState(level, place, there,
                ChuteLinks.Connect(level, place, there.SetValue(ChuteBlock.Facing, direction)));
        return InteractionResult.Success;
    }
}
