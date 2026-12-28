using ArcCreate.Contraptions.Actors;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Movement;

internal sealed class AttachedMovement : BlockMovement
{
    internal bool SupportsFront { get; init; }

    public override bool IsAttachedTowards(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return side == AttachedActorBlock.FacingOf(state).GetOpposite();
    }

    public override bool IsNotSupportive(BlockState state, Direction side)
    {
        return !SupportsFront && side == AttachedActorBlock.FacingOf(state);
    }
}
