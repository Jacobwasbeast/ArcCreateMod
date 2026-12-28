using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Travel;

namespace ArcCreate.Trains.Running;

internal sealed class StationSearch
{
    private const double MostSignalWeight = 200.0;
    private const double WeightPerTick = 2.0;
    private const double ShortestShare = 0.317837245195782;
    private const double MiddleShare = 0.414213562373095;

    private readonly Train _train;
    private readonly Func<StationVisit, bool> _accepts;
    private readonly PriorityQueue<Step, double> _frontier = new();
    private readonly Dictionary<TrackEdge, Arrival> _arrivals = new();
    private readonly HashSet<TrackEdge> _visited = new();
    private readonly Dictionary<TrackEdge, double> _penalties = new();
    private readonly TrackEdge _start;
    private readonly double _startPosition;
    private double _signalWeight;

    internal StationSearch(Train train, bool isForward, Func<StationVisit, bool> accepts)
    {
        _train = train;
        _accepts = accepts;
        _signalWeight = Math.Clamp(train.Navigation.TicksWaited * WeightPerTick, TrainPenalty.RedSignal,
            MostSignalWeight);
        TravellingPoint point = isForward ? train.Carriages[0].LeadingPoint : train.Carriages[^1].TrailingPoint;
        if (point.Edge == null)
            return;
        _start = isForward ? point.Edge : point.Edge.Opposite;
        _startPosition = isForward ? point.Position : point.Edge.Length - point.Position;
    }

    internal double Farthest { get; init; } = double.MaxValue;
    internal double? HighestCost { get; init; }
    internal IReadOnlyList<StationPoint> Destinations { get; init; } = Array.Empty<StationPoint>();

    internal StationVisit? Find()
    {
        if (_start == null)
            return null;
        if (HighestCost != null)
            CountTrains();
        var first = new Step(null, _start, _start.Length - _startPosition, _penalties.GetValueOrDefault(_start), null);
        if (!Inspect(ref first, _startPosition, _start.Length, false))
            return null;
        if (first.Found != null)
            return first.Found;
        _frontier.Enqueue(first, 0.0);
        while (_frontier.TryDequeue(out Step step, out _))
        {
            if (step.Found != null)
                return step.Found;
            if (step.Distance <= Farthest && _visited.Add(step.Edge))
                Expand(step);
        }

        return null;
    }

    internal TrackPath GetPath(StationVisit visit)
    {
        var turns = new List<EdgeEnds>();
        TrackEdge edge = visit.Edge;
        if (edge == _start && !visit.IsLap)
            return TrackPath.Empty;
        do
        {
            Arrival arrival = _arrivals[edge];
            if (arrival.WasChosen)
                turns.Add(edge.Ends);
            edge = arrival.From;
        } while (edge != _start);

        turns.Reverse();
        return new TrackPath(turns);
    }

    private void Expand(Step step)
    {
        TrackEdge edge = step.Edge;
        int choices = 0;
        foreach (TrackEdge next in edge.To.Edges)
            if (next.To != edge.From && edge.CanLeadTo(next))
                choices++;
        foreach (TrackEdge next in edge.To.Edges)
        {
            if (next.To == edge.From || !edge.CanLeadTo(next))
                continue;
            var following = new Step(edge, next, step.Distance + next.Length,
                step.Penalty + _penalties.GetValueOrDefault(next), null);
            bool isLap = next == _start;
            if (!Inspect(ref following, 0.0, isLap ? _startPosition : next.Length, isLap) || IsTooCostly(following))
                continue;
            _arrivals.TryAdd(next, new Arrival(edge, choices > 1));
            _frontier.Enqueue(following, following.Distance + following.Penalty + Estimate(edge, next));
        }
    }

    private bool Inspect(ref Step step, double start, double end, bool isLap)
    {
        TrackEdge edge = step.Edge;
        foreach (EdgePoint point in edge.Data.Points)
        {
            double position = point.GetPositionOn(edge);
            if (position < start || position > end)
                continue;
            if (IsTooCostly(step) || !point.CanPass(edge.To))
                return false;
            if (point is SignalBoundary signal)
                step = step with { Penalty = step.Penalty + MeasureSignal(signal, edge.To) };
            if (point is not StationPoint station)
                continue;
            Train present = station.PresentTrain;
            if (present != null && present != _train)
                step = step with { Penalty = step.Penalty + TrainPenalty.OccupiedStation };
            var visit = new StationVisit(station, edge, step.Distance - edge.Length + position, step.Penalty, isLap);
            if (station.CanApproachFrom(edge.To) && _accepts(visit))
            {
                step = step with { Found = visit };
                return true;
            }

            if (present != _train)
                step = step with { Penalty = step.Penalty + TrainPenalty.Station };
        }

        return !IsTooCostly(step);
    }

    private double MeasureSignal(SignalBoundary signal, TrackNode side)
    {
        if (signal.IsForcedRed(side))
            return TrainPenalty.ForcedSignal;
        if (_train.Railway.FindGroup(signal.GetGroup(side)) is not { } group || !group.IsOccupiedUnless(signal))
            return 0.0;
        double weight = _signalWeight;
        _signalWeight /= 2.0;
        return weight;
    }

    private bool IsTooCostly(Step step) => step.Distance + step.Penalty > HighestCost;

    private void CountTrains()
    {
        foreach (Train other in _train.Railway.Trains.All)
        {
            if (other == _train || other.Graph != _train.Graph)
                continue;
            double penalty = other.Penalty / 2.0;
            AddPenalty(other.Carriages[0].LeadingPoint.Edge, penalty);
            AddPenalty(other.Carriages[^1].TrailingPoint.Edge, penalty);
        }
    }

    private void AddPenalty(TrackEdge edge, double penalty)
    {
        if (edge == null)
            return;
        _penalties[edge] = _penalties.GetValueOrDefault(edge) + penalty;
        if (edge.Opposite is { } opposite)
            _penalties[opposite] = _penalties.GetValueOrDefault(opposite) + penalty;
    }

    private double Estimate(TrackEdge from, TrackEdge edge)
    {
        if (Destinations.Count == 0)
            return 0.0;
        double least = double.MaxValue;
        foreach (StationPoint destination in Destinations)
        {
            Vector3d offset = edge.To.Position - destination.Ends.First.Position;
            double x = Math.Abs(offset.X);
            double y = Math.Abs(offset.Y);
            double z = Math.Abs(offset.Z);
            double longest = Math.Max(x, Math.Max(y, z));
            double shortest = Math.Min(x, Math.Min(y, z));
            double middle = x + y + z - longest - shortest;
            double left = ShortestShare * shortest + MiddleShare * middle + longest + destination.Position;
            if (from.To.Location == destination.Ends.First)
                left -= edge.Length * 2.0;
            least = Math.Min(least, left);
        }

        return least;
    }

    private readonly record struct Arrival(TrackEdge From, bool WasChosen);

    private readonly record struct Step(TrackEdge From, TrackEdge Edge, double Distance, double Penalty,
        StationVisit? Found);
}
