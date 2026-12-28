using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class SignalScout : TravelGuide
{
    private const string SignalTag = "BlockingSignal";
    private const string SideTag = "BlockingSignalSide";
    private const string DistanceTag = "DistanceToSignal";
    private const string TicksTag = "TicksWaitingForSignal";
    private const double AtSignal = 1.0 / 16.0;
    private const double AtDestination = 0.5;
    private const double Margin = 0.25;
    private const double SteadyStep = 3.0;
    private const double ExtraDistance = 50.0;
    private const double LookInterval = 50.0;
    private const double LookWindow = 5.0;
    private const double FlattestDrop = 1.0 / 16.0;
    private const double Opposed = 1.0 / 64.0;
    private const double MildSlope = 0.225;

    private readonly Train _train;
    private readonly TravellingPoint _point = new();
    private readonly Dictionary<long, (SignalBoundary Signal, bool IsFirst)> _chain = new();
    private SignalFacing? _tracked;
    private double _trackedAt;
    private double _steadyBraking;
    private double _farthest;
    private int _turnsTaken;

    internal SignalScout(Train train)
    {
        _train = train;
    }

    internal SignalFacing? Waiting { get; private set; }
    internal double Distance { get; set; }
    internal int TicksWaited { get; private set; }
    internal double? NextCurve { get; private set; }
    private Navigation Navigation => _train.Navigation;

    internal bool IsCross =>
        Waiting is { } waiting && FindSignal(waiting)?.GetMode(waiting.IsFirst) == SignalMode.Cross;

    internal void Forget() => Waiting = null;

    internal void CountTick() => TicksWaited++;

    internal void Advance(double distance)
    {
        if (Waiting == null)
            return;
        bool wasBetweenLooks = Distance % LookInterval > LookWindow;
        Distance -= distance;
        if (wasBetweenLooks && Distance % LookInterval < LookWindow)
            Waiting = null;
    }

    internal void Look(double braking, double nearest)
    {
        if (Waiting is { } waiting && IsFree(waiting))
        {
            if (IsCross)
                _chain.Clear();
            Waiting = null;
        }

        NextCurve = null;
        if (Waiting == null)
        {
            Distance = double.MaxValue;
            TicksWaited = 0;
        }

        if (Distance <= AtSignal)
        {
            TicksWaited++;
            return;
        }

        _point.MoveTo(Navigation.IsBehind ? _train.Carriages[^1].TrailingPoint : _train.Carriages[0].LeadingPoint);
        _steadyBraking = braking + SteadyStep - braking % SteadyStep;
        _farthest = _steadyBraking < nearest ? nearest : Math.Min(_steadyBraking, Navigation.Distance);
        _turnsTaken = Navigation.TurnsTaken;
        _tracked = null;
        _chain.Clear();
        _point.Travel((Navigation.Distance + ExtraDistance) * (Navigation.IsBehind ? -1.0 : 1.0), this);
        if (_tracked != null && Waiting == null)
            ReserveChain();
    }

    internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
    {
        return Navigation.Path.Choose(choices, ref _turnsTaken);
    }

    internal override bool StopsAt(double distance, EdgePoint point, TrackNode from, TrackNode to)
    {
        if (_tracked == null && distance > _farthest)
            return true;
        if (point == Navigation.Destination && Navigation.Destination.CanApproachFrom(to))
            return true;
        if (point is not SignalBoundary signal)
            return false;
        long id = signal.GetGroup(to);
        if (_train.Railway.FindGroup(id) is not { } group)
            return false;
        bool isFirst = signal.IsPrimary(to);
        bool isCross = signal.GetMode(isFirst) == SignalMode.Cross;
        bool isTaken = !_train.IsDriven && (signal.IsForcedRed(isFirst) || group.IsOccupiedUnless(_train));
        if (_tracked != null)
            return FollowChain(signal, isFirst, id, distance, isCross, isTaken);
        if (isCross)
        {
            _tracked = new SignalFacing(signal.Id, isFirst);
            _trackedAt = distance;
            _chain[id] = (signal, isFirst);
        }

        if (isTaken)
        {
            Waiting = new SignalFacing(signal.Id, isFirst);
            Distance = distance;
            return !isCross;
        }

        if (!isCross && distance < Distance + Margin && distance < _steadyBraking)
            group.Reserve(signal);
        return false;
    }

    internal override void EnterCurve(double distance, TrackEdge edge)
    {
        if (!IsMildSlope(edge) && !(distance >= NextCurve))
            NextCurve = distance;
    }

    internal void Save(CompoundTag tag)
    {
        if (Waiting is not { } waiting)
            return;
        tag.PutLong(SignalTag, waiting.Id);
        tag.PutBoolean(SideTag, waiting.IsFirst);
        tag.PutDouble(DistanceTag, Distance);
        tag.PutInt(TicksTag, TicksWaited);
    }

    internal void Load(CompoundTag tag)
    {
        if (!tag.Contains(SignalTag))
            return;
        Waiting = new SignalFacing(tag.GetLong(SignalTag), tag.GetBoolean(SideTag));
        Distance = tag.GetDouble(DistanceTag);
        TicksWaited = tag.GetInt(TicksTag);
    }

    private static bool IsMildSlope(TrackEdge edge)
    {
        CurveEnd first = edge.Curve.First;
        CurveEnd second = edge.Curve.Second;
        double drop = Math.Abs(first.Start.Y - second.Start.Y);
        if (drop <= FlattestDrop)
            return false;
        Vector3d along =
            new Vector3d(first.Axis.X, 0.0, first.Axis.Z) + new Vector3d(second.Axis.X, 0.0, second.Axis.Z);
        return along.Length < Opposed && drop / edge.Length < MildSlope;
    }

    private bool FollowChain(SignalBoundary signal, bool isFirst, long group, double distance, bool isCross,
        bool isTaken)
    {
        _chain[group] = (signal, isFirst);
        if (isTaken)
        {
            Waiting = _tracked;
            Distance = _trackedAt;
        }

        if (isCross)
            return false;
        if (isTaken || distance >= Distance + Margin)
            return true;
        _tracked = null;
        ReserveChain();
        return false;
    }

    private void ReserveChain()
    {
        foreach ((long id, (SignalBoundary signal, _)) in _chain)
        {
            _train.Sections.Reserve(id);
            if (_train.Railway.FindGroup(id) is { } group)
                group.Reserve(signal);
        }

        _chain.Clear();
    }

    private SignalBoundary FindSignal(SignalFacing facing) => _train.Graph.FindPoint(facing.Id) as SignalBoundary;

    private bool IsFree(SignalFacing waiting)
    {
        if (_train.IsDriven || Navigation.Distance < AtDestination || FindSignal(waiting) is not { } signal)
            return true;
        if (signal.GetMode(waiting.IsFirst) == SignalMode.Cross)
            return IsChainFree();
        return _train.Railway.FindGroup(signal.GetGroup(waiting.IsFirst)) is not { } group ||
               !group.IsOccupiedUnless(_train);
    }

    private bool IsChainFree()
    {
        foreach ((long id, (SignalBoundary signal, bool isFirst)) in _chain)
        {
            if (_train.Railway.FindGroup(id) is not { } group)
                return true;
            if (signal.IsForcedRed(isFirst))
            {
                _train.Sections.ForgetReserved();
                return false;
            }

            if (group.IsOccupiedUnless(_train))
                return false;
        }

        return true;
    }
}
