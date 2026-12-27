using Arc.Api.BlockEntities;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Targets;

namespace ArcCreate.Trains.Stations;

internal static class CreateStations
{
    internal static BlockEntityType<StationBlockEntity> StationType { get; private set; }

    internal static void Register()
    {
        StationBlock block = CreateRegistry.AddBlock("track_station", new StationBlock(), TargetItem.MakeSettings());
        CreateRegistry.AddItem("track_station", new TargetItem(block, EdgePointKind.Station));
        StationType = CreateRegistry.AddType("track_station", () => new StationBlockEntity(), block);
        StationPackets.Register();
    }
}
