using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Movement;

internal class FrontedMovement : BlockMovement
{
    public override bool IsNotSupportive(BlockState state, Direction side)
    {
        return side == FacingKineticBlock.FacingOf(state);
    }
}
