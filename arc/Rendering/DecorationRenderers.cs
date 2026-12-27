using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using ArcCreate.Decoration.Bells;
using ArcCreate.Decoration.Clocks;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Decoration.Displays;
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
        ModelLoadingRegistry.Register(TableClothModels.Load);
        ModelLoadingRegistry.Register(BellRenderer.Load);
        ModelLoadingRegistry.Register(DeskBellRenderer.Load);
        ModelLoadingRegistry.Register(ClockRenderer.Load);
        DecorationJoinings.Register();
        CopycatModels.Register();
        EntityRendererRegistry.Instance.Register(CreateSeats.SeatType,
            (dispatcher, context) => new HiddenRenderer(dispatcher));
        BlockEntityRendererRegistry renderers = BlockEntityRendererRegistry.Instance;
        renderers.Register(CreateDoors.SlidingDoorType, dispatcher => new SlidingDoorRenderer());
        renderers.Register(CreateCloths.TableClothType, dispatcher => new TableClothRenderer());
        renderers.Register(CreateDisplays.PlacardType, dispatcher => new PlacardRenderer());
        renderers.Register(CreateDisplays.NixieTubeType, dispatcher => new NixieTubeRenderer());
        renderers.Register(CreateDisplays.DisplayBoardType, dispatcher => new DisplayBoardRenderer());
        renderers.Register(CreateBells.PeculiarType, dispatcher => BellRenderer.MakePeculiar());
        renderers.Register(CreateBells.HauntedType, dispatcher => BellRenderer.MakeHaunted());
        renderers.Register(CreateBells.DeskType, dispatcher => new DeskBellRenderer());
        renderers.Register(CreateClocks.ClockType, dispatcher => new ClockRenderer());
    }
}
