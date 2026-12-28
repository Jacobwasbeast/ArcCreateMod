using ArcCreate.Contraptions.Actors;
using ArcCreate.Portable;
using ArcCreate.Wrenches;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Contraptions.Actors;

internal sealed class InterfacePainter : ActorPainter
{
    private readonly PortableParts _parts;

    internal InterfacePainter(PortableParts parts)
    {
        _parts = parts;
    }

    internal override void Draw(ActorContext context, float partialTicks)
    {
        SteadyExtension extension = MovedInterface.Of(context).Extension;
        BlockPos pos = context.Block.Pos;
        _parts.Draw(TurnableBlock.FacingOf(context.State), extension.IsSettled, extension.Get(partialTicks), pos.X,
            pos.Y, pos.Z);
    }
}
