using ArcCreate.Trains.Stations;

namespace ArcCreate.Trains.Running;

internal sealed record Route(StationPoint Destination, double Distance, double Cost, TrackPath Path, bool IsBehind);
