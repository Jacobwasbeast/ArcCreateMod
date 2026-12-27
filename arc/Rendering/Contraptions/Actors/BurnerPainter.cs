using ArcCreate.Burners;
using ArcCreate.Contraptions.Actors;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class BurnerPainter : ActorPainter
{
    internal override void Draw(ActorContext context, float partialTicks)
    {
        HeatLevel heat = BurnerBlock.HeatOf(context.State);
        if (heat == HeatLevel.None)
            return;
        BlockPos pos = context.Block.Pos;
        BurnerRenderer.Draw(heat.IsAtLeast(HeatLevel.Fading) ? heat : HeatLevel.Fading, BurnerActor.HeadOf(context),
            pos, pos.X, pos.Y, pos.Z, partialTicks);
    }
}
