using ArcCreate.Contraptions.Actors;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class RollerPainter : ActorPainter
{
    internal override void Draw(ActorContext context, float partialTicks)
    {
        BlockPos pos = context.Block.Pos;
        RollingParts.DrawRoller(AttachedActorBlock.FacingOf(context.State),
            ActorSpin.Of(context).GetAngle(context, partialTicks), pos.X, pos.Y, pos.Z);
    }
}
