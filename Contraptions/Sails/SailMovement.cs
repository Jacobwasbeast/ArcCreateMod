using ArcCreate.Contraptions.Movement;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Sails;

internal sealed class SailMovement : BlockMovement
{
    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side.Axis != TurnableBlock.FacingOf(state).Axis;
    }

    public override bool IsNotSupportive(BlockState state, Direction side)
    {
        return side.Axis == TurnableBlock.FacingOf(state).Axis;
    }
}
