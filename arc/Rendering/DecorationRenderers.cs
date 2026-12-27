using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Decoration.Doors;
using ArcCreate.Decoration.Seats;
using ArcCreate.Rendering.Connected;
using ArcCreate.Rendering.Copycats;

namespace ArcCreate.Rendering;

internal static class DecorationRenderers
{
    internal static void Register()
    {
        ModelLoadingRegistry.Register(JoinedTextures.Load);
        ModelLoadingRegistry.Register(GirderModels.Load);
        ModelLoadingRegistry.Register(SlidingDoorRenderer.Load);
        DecorationJoinings.Register();
        CopycatModels.Register();
        EntityRendererRegistry.Instance.Register(CreateSeats.SeatType,
            (dispatcher, context) => new HiddenRenderer(dispatcher));
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(CreateDoors.SlidingDoorType, dispatcher => new SlidingDoorRenderer());
    }
}
