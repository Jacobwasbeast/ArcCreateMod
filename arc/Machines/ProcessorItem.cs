using ArcCreate.Belts;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Machines;

public sealed class ProcessorItem : KineticItem
{
    public ProcessorItem(KineticBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (direction != Direction.UP || !IsWorkSpace(level.GetBlockState(pos)))
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        BlockPos above = pos.Above(2);
        return level.GetBlockState(above).GetBlock().MayReplaceWithPlace(level, above)
            ? base.UseOn(player, level, above, hand, direction, hitX, hitY, hitZ, simulate)
            : InteractionResult.Fail;
    }

    private static bool IsWorkSpace(BlockState state)
    {
        return state.GetBlock() is BasinBlock ||
               (BeltBlock.IsBelt(state) && BeltBlock.SlopeOf(state) == BeltSlope.Horizontal);
    }
}
