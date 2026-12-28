using Arc.Api.BlockEntities;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Targets;

namespace ArcCreate.Trains.Stations;

internal static class CreateStations
{
    internal static BlockEntityType<StationBlockEntity> StationType { get; private set; }
    internal static StationBlock Station { get; private set; }

    internal static void Register()
    {
        Station = CreateRegistry.AddBlock("track_station", new StationBlock(), TargetItem.MakeSettings());
        CreateRegistry.AddItem("track_station", new TargetItem(Station, EdgePointKind.Station));
        StationType = CreateRegistry.AddType("track_station", () => new StationBlockEntity(), Station);
        StationPackets.Register();
    }
}
