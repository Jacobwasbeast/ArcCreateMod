using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Travel;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Relocation;

internal sealed class TrainSpot
{
    private readonly TrackGraph _graph;
    private readonly List<(TrackEdge Edge, double Position)> _wheels = new();
    private readonly List<Vector3d> _places = new();

    private TrainSpot(TrackGraph graph)
    {
        _graph = graph;
    }

    internal bool IsFree { get; private set; }
    internal IReadOnlyList<Vector3d> Places => _places;

    internal static TrainSpot Find(Train train, Level level, TrackPick pick)
    {
        if (TrackSpots.Find(level, pick) is not { Edge: { } edge } start || start.Position < 0.0 ||
            start.Position > edge.Length)
            return null;
        var spot = new TrainSpot(start.Graph);
        bool fits = spot.Follow(train, new TravellingPoint(edge, start.Position));
        spot.IsFree = fits && !spot.IsOccupied(train, Railway.GetDimension(level));
        return spot;
    }

    internal void Take(Train train)
    {
        int last = _wheels.Count - 1;
        foreach (TravellingPoint wheel in train.GetWheels())
        {
            wheel.MoveTo(_wheels[last].Edge, _wheels[last].Position);
            last--;
        }

        train.Settle(_graph);
    }

    private bool Follow(Train train, TravellingPoint scout)
    {
        var guide = new SpotGuide();
        foreach (double distance in MeasureWheels(train))
        {
            scout.Travel(distance, guide);
            _wheels.Add((scout.Edge, scout.Position));
            _places.Add(scout.Place);
            if (scout.IsBlocked)
                return false;
        }

        return true;
    }

    private bool IsOccupied(Train train, int dimension)
    {
        for (int i = 1; i < _places.Count; i++)
            if (TrainCollision.IsOccupied(train, _graph, new TrainSpan(_places[i - 1], _places[i], dimension)))
            {
                _places.RemoveRange(i + 1, _places.Count - i - 1);
                return true;
            }

        return false;
    }

    private static IEnumerable<double> MeasureWheels(Train train)
    {
        for (int i = train.Carriages.Count - 1; i >= 0; i--)
        {
            Carriage carriage = train.Carriages[i];
            yield return i == train.Carriages.Count - 1 ? 0.0 : train.Spacings[i] - TrainBogey.WheelSpacing;
            yield return TrainBogey.WheelSpacing;
            if (!carriage.HasTwoBogeys)
                continue;
            yield return carriage.Spacing - TrainBogey.WheelSpacing;
            yield return TrainBogey.WheelSpacing;
        }
    }

    private sealed class SpotGuide : TravelGuide
    {
        internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
        {
            return Steering.Choose(point, choices, SteerDirection.None);
        }

        internal override bool StopsAtPortal(EdgeEnds ends) => true;
    }
}
