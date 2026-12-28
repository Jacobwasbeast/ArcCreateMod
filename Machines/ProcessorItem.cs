using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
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
        if (!WorkSpace.IsAt(level, pos, direction))
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        return WorkSpace.FindPlaceAbove(level, pos) is { } place
            ? base.UseOn(player, level, place, hand, direction, hitX, hitY, hitZ, simulate)
            : InteractionResult.Fail;
    }
}
