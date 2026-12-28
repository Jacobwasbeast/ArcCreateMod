using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Stations;

namespace ArcCreate.Trains.Running;

internal readonly record struct StationVisit(StationPoint Station, TrackEdge Edge, double Distance, double Penalty,
    bool IsLap)
{
    internal double Cost => Distance + Penalty;
}
