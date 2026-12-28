using Arc.Api.Client.Rendering;
using ArcCreate.Rendering.Contraptions.Actors;
using ArcCreate.Trains.Bogeys;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Stations;

namespace ArcCreate.Rendering.Trains;

internal static class TrainRenderers
{
    internal static void Register(BlockEntityRendererRegistry renderers)
    {
        renderers.Register(CreateBogeys.BogeyType, dispatcher => new BogeyRenderer());
        renderers.Register(CreateStations.StationType, dispatcher => new StationRenderer());
        EntityRendererRegistry.Instance.Register(CreateCarriages.EntityType,
            (dispatcher, context) => new CarriageRenderer(dispatcher));
        CarriageCouplings.Register();
        ActorPainter.Register(CreateDriving.Controls, new ControlsPainter());
        TrainHud.Register();
        DrivePrompts.Register();
        ThrottleControl.Register();
        TrainReceivers.Register();
        MovingTrains.Register();
    }
}
