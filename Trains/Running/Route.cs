using ArcCreate.Trains.Stations;

namespace ArcCreate.Trains.Running;

internal sealed record Route(StationPoint Destination, double Distance, double Cost, TrackPath Path, bool IsBehind)
{
    internal static Route Stay(StationPoint station) => new(station, 0.0, 0.0, TrackPath.Empty, false);
}
