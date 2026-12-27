using ArcCreate.Contraptions.Movement;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Elevators;

internal sealed class ElevatorPulleyMovement : BlockMovement
{
    public override bool IsAllowed(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockEntity(pos) is not ElevatorPulleyBlockEntity { IsRunning: true } &&
               base.IsAllowed(level, pos, state);
    }
}
