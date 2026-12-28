using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;

namespace ArcCreate.Trains.Carriages;

internal sealed class CarriageApproach
{
    private const int LongestWait = CarriagePackets.Interval * 2;

    private readonly Carriage _carriage;
    private readonly CarriagePresence _presence;
    private readonly List<WheelApproach> _wheels = new();
    private CarriageReport _report;
    private LoosePlace? _loosely;
    private LoosePlace? _loosePace;
    private double _distance;
    private int _ticks;
    private bool _isResting;

    internal CarriageApproach(Carriage carriage, CarriagePresence presence)
    {
        _carriage = carriage;
        _presence = presence;
        Add(carriage.LeadingBogey);
        if (carriage.HasTwoBogeys)
            Add(carriage.TrailingBogey);
    }

    internal void Aim(CarriageReport report)
    {
        Train train = _carriage.Train;
        bool isFirst = !_presence.IsPlaced;
        LoosePlace? before = _report?.Loose;
        _isResting = report.IsSameAs(_report);
        _report = report;
        _ticks = 0;
        _loosely = null;
        _loosePace = null;
        train.IsDerailed = report.Graph == 0L;
        train.Graph = train.IsDerailed ? null : train.Railway.FindGraph(report.Graph) ?? train.Graph;
        if (report.Loose is { } loose)
        {
            AimLoosely(loose, before);
            return;
        }
        if (train.Graph is not { } graph || !AimWheels(graph, report.Wheels, isFirst || before != null))
            return;
        _presence.IsPlaced = true;
        if (isFirst)
            train.Navigation.ShowDistance(report.Distance);
        _distance = report.IsLeading && !isFirst ? report.Distance - train.Navigation.Distance : 0.0;
    }

    internal void Step()
    {
        if (_report == null || _isResting && _ticks >= CarriagePackets.Interval)
            return;
        bool hasArrived = _ticks >= CarriagePackets.Interval;
        double share = 1.0 / CarriagePackets.Interval;
        if (_ticks >= LongestWait)
            share /= _ticks - LongestWait + 1;
        _ticks++;
        if (_report.Loose is { } target)
        {
            Drift(target, hasArrived ? _loosePace : _loosely, share);
            return;
        }
        if (_carriage.Train.Graph == null)
            return;
        if (_distance != 0.0 && !hasArrived)
            _carriage.Train.Navigation.ShowDistance(_carriage.Train.Navigation.Distance + share * _distance);
        foreach (WheelApproach wheel in _wheels)
            wheel.Step(share, hasArrived);
    }

    private void Add(TrainBogey bogey)
    {
        _wheels.Add(new WheelApproach(bogey.Leading));
        _wheels.Add(new WheelApproach(bogey.Trailing));
    }

    private bool AimWheels(TrackGraph graph, IReadOnlyList<WheelPlace> places, bool jumps)
    {
        bool isKnown = places.Count == _wheels.Count;
        for (int i = 0; isKnown && i < places.Count; i++)
            isKnown = FindEdge(graph, places[i]) != null;
        for (int i = 0; isKnown && i < places.Count; i++)
            _wheels[i].Aim(FindEdge(graph, places[i]), places[i].Position, jumps);
        return isKnown;
    }

    private void AimLoosely(LoosePlace target, LoosePlace? before)
    {
        if (!_presence.IsPlaced || _presence.Place is not { } place || _presence.FrontAnchor is not { } front ||
            _presence.BackAnchor is not { } back)
            MoveTo(target);
        else
            _loosely = target.Since(new LoosePlace(place, front, back));
        _loosePace = before is { } old ? target.Since(old) : new LoosePlace();
        _presence.IsPlaced = true;
    }

    private void Drift(LoosePlace target, LoosePlace? distance, double share)
    {
        if (distance is not { } step || _presence.Place is not { } place ||
            _presence.FrontAnchor is not { } front || _presence.BackAnchor is not { } back)
        {
            MoveTo(target);
            return;
        }
        _presence.Place = place + step.Place * share;
        _presence.FrontAnchor = front + step.Front * share;
        _presence.BackAnchor = back + step.Back * share;
    }

    private void MoveTo(LoosePlace target)
    {
        _presence.Place = target.Place;
        _presence.FrontAnchor = target.Front;
        _presence.BackAnchor = target.Back;
    }

    private static TrackEdge FindEdge(TrackGraph graph, WheelPlace place)
    {
        TrackNode to = graph.FindNode(place.To);
        return to == null ? null : graph.FindNode(place.From)?.FindEdge(to);
    }
}
