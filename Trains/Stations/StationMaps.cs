using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Tools;
using ConsolesForever.Levels.Storage;

namespace ArcCreate.Trains.Stations;

internal static class StationMaps
{
    private const double Reach = 63.0;

    internal static bool IsMap(ItemInstance item) => item.GetItem() is MapItem;

    internal static void Toggle(Player player, ItemInstance item, StationPoint station)
    {
        int id = MapItem.GetMapId(item);
        if (MapItem.GetSavedDataIfExists(id, player.Level) is not { } map ||
            FindMark(map, station, Railway.Server) == null)
            return;
        if (!station.Maps.Remove(id))
            station.Maps.Add(id);
        Railway.Server.Announce(station);
    }

    internal static (double X, double Z)? FindMark(MapItemSavedData map, StationPoint station, Railway railway)
    {
        if (station.Ends.First.Dimension != map.Dimension ||
            railway.FindGraphOf(station)?.FindEdge(station.Ends) is not { } edge)
            return null;
        Vector3d place = edge.GetPosition(edge.Length == 0.0 ? 0.0 : station.Position / edge.Length);
        double scale = 1 << map.Scale;
        double x = (place.X - map.XCenter) / scale;
        double z = (place.Z - map.ZCenter) / scale;
        return x is < -Reach or > Reach || z is < -Reach or > Reach ? null : (x, z);
    }
}
