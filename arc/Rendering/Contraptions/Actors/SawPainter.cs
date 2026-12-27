using ArcCreate.Contraptions.Actors;
using ArcCreate.Kinetics;
using ArcCreate.Saws;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class SawPainter : ActorPainter
{
    internal override void Draw(ActorContext context, float partialTicks)
    {
        BlockState state = context.State;
        Direction facing = FacingKineticBlock.FacingOf(state);
        bool isCutting = context.Contraption.IsStalled
            ? SawActor.IsUpright(context)
            : context.AnimationSpeed != 0.0f && !context.IsHeadedTowards(facing.GetOpposite());
        BlockPos pos = context.Block.Pos;
        DirectionAxis axis = KineticBlock.AxisOf(state);
        SawRenderer.DrawBlade(state, isCutting ? 1.0f : 0.0f, pos.X, pos.Y, pos.Z);
        SawRenderer.DrawShaft(state, axis, RotationClock.GetOffset(axis, pos), pos.X, pos.Y, pos.Z);
    }
}
