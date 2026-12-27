using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Deployers;

internal sealed class DeployerItem : KineticItem
{
    private readonly DeployerBlock _block;

    internal DeployerItem(DeployerBlock block) : base(block)
    {
        _block = block;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        if (AlignedPlacement.IsWanted(player, level, pos, _block))
            return AlignedPlacement.Place(player, level, pos, hand, state, FacingKineticBlock.FacingOf(state).Axis,
                (hitX, hitY, hitZ), simulate);
        if (!WorkSpace.IsAt(level, pos, direction))
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        return WorkSpace.FindPlaceAbove(level, pos) is { } place
            ? base.UseOn(player, level, place, hand, direction, hitX, hitY, hitZ, simulate)
            : InteractionResult.Fail;
    }
}
