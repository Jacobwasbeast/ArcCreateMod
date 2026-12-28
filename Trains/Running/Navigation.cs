using System;
using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class Navigation
{
    private const string DestinationTag = "Destination";
    private const string DistanceTag = "DistanceToDestination";
    private const string StartTag = "DistanceStartedAt";
    private const string BehindTag = "BehindTrain";
    private const string AnnounceTag = "AnnounceArrival";
    private const string PathTag = "Path";
    private const double DepartureView = 4.5;
    private const double Overshoot = 0.25;
    private const double Nearly = 1.0 / 32.0;
    private const double MostMissed = -10.0;
    private const double SlowZone = 10.0;
    private const double AnnouncedTrip = 100.0;
    private const double ShortestView = 32.0;
    private const double RefreshInterval = 100.0;
    private const double RefreshWindow = 20.0;
    private const int CrossRefresh = 100;

    private readonly Train _train;
    private readonly SignalScout _scout;
    private int _turnsTaken;

    internal Navigation(Train train)
    {
        _train = train;
        _scout = new SignalScout(train);
    }

    internal StationPoint Destination { get; private set; }
    internal double Distance { get; private set; }
    internal double StartDistance { get; private set; }
    internal bool IsBehind { get; private set; }
    internal bool IsArrivalAnnounced { get; set; } = true;
    internal TrackPath Path { get; private set; } = TrackPath.Empty;
    internal int TurnsTaken => _turnsTaken;
    internal int TicksWaited => _scout.TicksWaited;
    internal double SignalDistance => _scout.Distance;
    internal bool IsWaiting => _scout.Waiting != null;
    private double Direction => IsBehind ? -1.0 : 1.0;

    internal bool IsWaitingFor(SignalBoundary signal) => _scout.Waiting?.Id == signal.Id;

    internal void ReachSignal() => _scout.Distance = 0.0;

    internal void ForgetSignal() => _scout.Forget();

    internal TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices)
    {
        return Destination == null
            ? Steering.Choose(point, choices, _train.Steering)
            : Path.Choose(choices, ref _turnsTaken);
    }

    internal void Tick()
    {
        if (Destination == null)
            return;
        if (!HasDriver(IsBehind))
        {
            Cancel();
            return;
        }

        Destination.ReserveFor(_train);
        TrainEngine engine = _train.Engine;
        double braking = engine.BrakingDistance;
        double view = _train.Station == null ? 0.0 : DepartureView;
        _scout.Look(braking, view);
        double distance = (IsWaiting ? _scout.Distance : Distance) + Overshoot;
        if (distance > Nearly && _train.Station != null)
        {
            if (IsWaiting && _scout.Distance < view)
            {
                _scout.CountTick();
                return;
            }

            _train.LeaveStation();
        }

        _train.IsBackwards = IsBehind;
        if (distance < MostMissed)
        {
            Cancel();
            return;
        }

        if (distance - Math.Abs(engine.Speed) < Nearly)
        {
            engine.Speed = Math.Max(distance, Nearly) * Direction;
            return;
        }

        engine.Burn(_train.Carriages);
        double fastest = engine.TopSpeed * distance / SlowZone;
        if (distance < SlowZone && engine.Speed * Direction > fastest)
        {
            engine.Speed += (fastest - Math.Abs(engine.Speed)) * 0.5 * Direction;
            return;
        }

        engine.TargetSpeed = ChooseSpeed(distance, braking) * Direction;
        _train.Approach(1.0);
    }

    internal void ShowDistance(double distance) => Distance = distance;

    internal void Advance(double distance)
    {
        if (Destination == null)
            return;
        double covered = distance * Direction;
        double last = Distance;
        Distance -= covered;
        bool isCrossWaiting = _scout.IsCross && _scout.TicksWaited % CrossRefresh == CrossRefresh / 2;
        _scout.Advance(covered);
        if ((isCrossWaiting || PassesRefresh(last)) && !_train.Sections.HasReserved &&
            _train.Runner.StartStep() is { } route)
            Start(route);
    }

    internal void Arrive()
    {
        Distance = 0.0;
        Path = TrackPath.Empty;
        Destination = null;
        _scout.Forget();
    }

    internal void Cancel()
    {
        Distance = 0.0;
        Path = TrackPath.Empty;
        if (Destination == null)
            return;
        Destination.Release(_train);
        Destination = null;
        _train.Runner.Interrupt();
        _train.Sections.ForgetReserved();
    }

    internal bool Start(Route route)
    {
        if (route == null)
        {
            StartDistance = 0.0;
            Cancel();
            return false;
        }

        if (Destination != route.Destination && !HasDriver(route.IsBehind))
            return false;
        Distance = route.Distance;
        IsArrivalAnnounced &= Distance <= AnnouncedTrip;
        Path = route.Path;
        _turnsTaken = 0;
        IsBehind = route.IsBehind;
        _train.Sections.ForgetReserved();
        _scout.Forget();
        if (Destination == null)
            StartDistance = Distance;
        else if (Destination != route.Destination)
            Destination.Release(_train);
        Destination = route.Destination;
        return true;
    }

    internal Route FindRoute(IReadOnlyList<StationPoint> destinations, double? highestCost)
    {
        bool isBound = Destination != null;
        Route ahead = isBound && IsBehind || !CanDriveForward
            ? null
            : FindRoute(destinations, highestCost, true);
        Route behind = isBound && !IsBehind || !CanDriveBack
            ? null
            : FindRoute(destinations, highestCost, false);
        if (ahead == null || behind == null)
            return ahead ?? behind;
        bool isAheadBetter = highestCost == null ? ahead.Distance < behind.Distance : ahead.Cost < behind.Cost;
        return isAheadBetter ? ahead : behind;
    }

    internal StationPoint FindNearest(bool isForward)
    {
        if (_train.Graph == null)
            return null;
        double braking = _train.Engine.BrakingDistance;
        double nearest = braking * 0.75;
        var search = new StationSearch(_train, isForward, visit =>
            visit.Distance >= nearest && (visit.Station.PresentTrain is not { } present || present == _train))
        {
            Farthest = Math.Max(ShortestView, braking * 1.5)
        };
        return search.Find()?.Station;
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        if (Destination == null)
            return tag;
        tag.PutLong(DestinationTag, Destination.Id);
        tag.PutDouble(DistanceTag, Distance);
        tag.PutDouble(StartTag, StartDistance);
        tag.PutBoolean(BehindTag, IsBehind);
        tag.PutBoolean(AnnounceTag, IsArrivalAnnounced);
        tag.Put(PathTag, Path.Save(_turnsTaken));
        _scout.Save(tag);
        return tag;
    }

    internal void Load(CompoundTag tag)
    {
        Destination = _train.Graph?.FindPoint(tag.GetLong(DestinationTag)) as StationPoint;
        if (Destination == null)
            return;
        Distance = tag.GetDouble(DistanceTag);
        StartDistance = tag.GetDouble(StartTag);
        IsBehind = tag.GetBoolean(BehindTag);
        IsArrivalAnnounced = tag.GetBoolean(AnnounceTag);
        Path = TrackPath.Load(tag.GetList(PathTag, Tag.TagCompound));
        _scout.Load(tag);
    }

    private bool CanDriveForward => _train.IsPaused || _train.HasFrontDriver;
    private bool CanDriveBack => _train.IsPaused || _train.IsDoubleEnded && _train.HasBackDriver;

    private bool HasDriver(bool isBehind)
    {
        if (_train.IsPaused)
            return true;
        if (isBehind ? _train.HasBackDriver : _train.HasFrontDriver)
        {
            _train.Status.FindDriver();
            return true;
        }

        _train.Status.MissDriver(isBehind ? _train.HasFrontDriver : _train.HasBackDriver);
        return false;
    }

    private bool PassesRefresh(double last)
    {
        return last > RefreshInterval && last % RefreshInterval > RefreshWindow &&
               Distance % RefreshInterval <= RefreshWindow;
    }

    private double ChooseSpeed(double distance, double braking)
    {
        TrainEngine engine = _train.Engine;
        double top = engine.TopSpeed * engine.Throttle;
        double turning = Math.Min(top, engine.TopTurnSpeed);
        double speed = distance > braking ? top : 0.0;
        double slowing = braking - turning * turning / (2.0 * engine.Acceleration);
        return _scout.NextCurve is { } curve && curve <= slowing ? Math.Min(speed, turning) : speed;
    }

    private Route FindRoute(IReadOnlyList<StationPoint> destinations, double? highestCost, bool isForward)
    {
        if (_train.Graph == null)
            return null;
        var search = new StationSearch(_train, isForward, visit => Contains(destinations, visit.Station))
        {
            HighestCost = highestCost,
            Destinations = destinations
        };
        return search.Find() is { } visit
            ? new Route(visit.Station, visit.Distance, visit.Cost, search.GetPath(visit), !isForward)
            : null;
    }

    private static bool Contains(IReadOnlyList<StationPoint> stations, StationPoint station)
    {
        for (int i = 0; i < stations.Count; i++)
            if (stations[i] == station)
                return true;
        return false;
    }
}
