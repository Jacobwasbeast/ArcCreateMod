using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class DrillPainter : ActorPainter
{
    internal override void Draw(ActorContext context, float partialTicks)
    {
        Direction facing = FacingKineticBlock.FacingOf(context.State);
        BlockPos pos = context.Block.Pos;
        float angle = ActorSpin.Of(context).GetAngle(context, partialTicks);
        MachineParts.DrillHead.Draw(pos.X, pos.Y, pos.Z, facing, facing.Axis,
            AxisMath.IsPositive(facing) ? angle : -angle);
    }
}
