using Arc.Api.BlockEntities;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Targets;

namespace ArcCreate.Trains.Observers;

internal static class CreateObservers
{
    internal static BlockEntityType<TrackObserverBlockEntity> ObserverType { get; private set; }

    internal static void Register()
    {
        TrackObserverBlock block =
            CreateRegistry.AddBlock("track_observer", new TrackObserverBlock(), TargetItem.MakeSettings());
        CreateRegistry.AddItem("track_observer", new TargetItem(block, EdgePointKind.Observer));
        ObserverType = CreateRegistry.AddType("track_observer", () => new TrackObserverBlockEntity(), block);
    }
}
