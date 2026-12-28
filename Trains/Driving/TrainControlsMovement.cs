using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Driving;

internal sealed class TrainControlsMovement : BlockMovement
{
    public override BlockState Capture(Level level, BlockPos pos, BlockState state)
    {
        return TrainControlsBlock.SetOpen(state, true);
    }
}
