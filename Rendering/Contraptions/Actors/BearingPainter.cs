using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class BearingPainter : ActorPainter
{
    internal override void Draw(ActorContext context, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(context.State);
        BlockPos pos = context.Block.Pos;
        Contraption contraption = context.Contraption;
        float angle = contraption.Stabilizes(facing, pos)
            ? -contraption.Entity.GetTurnAround(facing.Axis, partialTicks)
            : 0.0f;
        SpinningParts.BearingTop.Draw(pos.X, pos.Y, pos.Z, facing, facing.Axis, angle);
        SpinningParts.ShaftHalf.Draw(pos.X, pos.Y, pos.Z, facing.GetOpposite(), facing.Axis, 0.0f);
    }
}
