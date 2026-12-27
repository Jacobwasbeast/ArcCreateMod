using System;
using System.Collections.Generic;
using ArcCreate.Trains.Driving;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Sounds;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Trains.Running;

internal sealed class Train
{
    private const string IdTag = "Id";
    private const string OwnerTag = "Owner";
    private const string GraphTag = "Graph";
    private const string CarriagesTag = "Carriages";
    private const string SpacingsTag = "CarriageSpacing";
    private const string DoubleEndedTag = "DoubleEnded";
    private const string NameTag = "Name";
    private const string LookTag = "IconType";
    private const string ColorTag = "MapColorIndex";
    private const string StationTag = "Station";
    private const string BackwardsTag = "Backwards";
    private const string DerailedTag = "Derailed";
    private const string NavigationTag = "Navigation";
    private const string RunnerTag = "Runtime";
    private const double HighestStretch = 4.0;
    private const double NearStation = 5.0;
    private const double FastestCrash = 0.5;
    private const int MailInterval = 20;

    private readonly double[] _tensions;
    private readonly TrackReturn _return;
    private readonly ArrivalMusic _arrivalMusic;
    private int _untilMail;

    internal Train(Railway railway, long id, string owner, IReadOnlyList<Carriage> carriages, int[] spacings,
        bool isDoubleEnded)
    {
        Railway = railway;
        Id = id;
        Owner = owner;
        Carriages = carriages;
        Spacings = spacings;
        IsDoubleEnded = isDoubleEnded;
        _tensions = new double[spacings.Length];
        _return = new TrackReturn(this);
        _arrivalMusic = new ArrivalMusic(this);
        Status = new TrainStatus(this);
        Sections = new TrainSections(this);
        Observers = new TrainObservers(this);
        Navigation = new Navigation(this);
        Runner = new ScheduleRunner(this);
        for (int i = 0; i < carriages.Count; i++)
            carriages[i].Join(this, i);
    }

    internal Railway Railway { get; }
    internal long Id { get; }
    internal string Owner { get; }
    internal IReadOnlyList<Carriage> Carriages { get; }
    internal int[] Spacings { get; }
    internal bool IsDoubleEnded { get; }
    internal TrainEngine Engine { get; } = new();
    internal TrainStatus Status { get; }
    internal TrainSections Sections { get; }
    internal TrainObservers Observers { get; }
    internal Navigation Navigation { get; }
    internal ScheduleRunner Runner { get; }
    internal bool IsScheduled { get; set; }
    internal TrackGraph Graph { get; set; }
    internal string Name { get; set; } = string.Empty;
    internal string ShownName => Name.Length > 0 ? Name : L10N.GetString("create.train.unnamed");
    internal int Look { get; set; }
    internal int MapColor { get; set; }
    internal bool IsDerailed { get; set; }
    internal bool IsDriven { get; set; }
    internal bool IsBackwards { get; set; }
    internal SteerDirection Steering { get; set; }
    internal Carriage Waiting { get; set; }
    internal long StationId { get; private set; }
    internal bool IsPaused => Runner.IsPaused;
    internal StationPoint Station => StationId == 0L ? null : Graph?.FindPoint(StationId) as StationPoint;

    internal bool HasFrontDriver
    {
        get
        {
            foreach (Carriage carriage in Carriages)
                if (carriage.HasFrontDriver)
                    return true;
            return false;
        }
    }

    internal bool HasBackDriver
    {
        get
        {
            foreach (Carriage carriage in Carriages)
                if (carriage.HasBackDriver)
                    return true;
            return false;
        }
    }

    internal double Penalty
    {
        get
        {
            if (IsDriven)
                return TrainPenalty.DrivenTrain;
            if (IsPaused)
                return TrainPenalty.IdleTrain;
            if (Navigation is { IsWaiting: true, TicksWaited: > 0 })
                return TrainPenalty.WaitingTrain + Math.Min(Navigation.TicksWaited / 20, 1000);
            bool isArriving = Navigation is { Destination: not null, Distance: < 50.0 } or { SignalDistance: < 20.0 };
            return isArriving ? TrainPenalty.ArrivingTrain : TrainPenalty.AnyTrain;
        }
    }

    internal bool CanDisassemble
    {
        get
        {
            foreach (Carriage carriage in Carriages)
                if (carriage.IsBetweenDimensions || carriage.Body is not { IsStraight: true })
                    return false;
            return true;
        }
    }

    internal TrainPlace? FindPlace()
    {
        foreach (Carriage carriage in Carriages)
            foreach (CarriagePresence presence in carriage.Presences)
                if (presence.Place is { } place)
                    return new TrainPlace(place.ToBlockPos(), presence.Dimension);
        return null;
    }

    internal void Prepare()
    {
        Status.Tick();
        if (Graph == null)
            _return.Tick();
        Sections.Tick();
        if (Graph != null)
            Observers.Tick();
    }

    internal void Tick()
    {
        if (Graph == null)
        {
            foreach (Carriage carriage in Carriages)
                carriage.ManageBodies();
            FindDrivers();
            return;
        }

        if (Station is { } station && --_untilMail < 0)
            ExchangeMail(station);
        FindDrivers();
        Runner.Tick();
        Navigation.Tick();
        SlowDown();
        double stretch = MeasureCouplings(out bool isStalled);
        double distance = Waiting != null || isStalled ? 0.0 : Engine.Speed;
        if (!isStalled)
            Engine.Resume();
        distance = MoveCarriages(distance, ref stretch, out bool isBlocked);
        if (Graph == null)
            return;
        if (isBlocked)
            Halt("end_of_track");
        else if (stretch > HighestStretch)
            Derail();
        else if (Engine.Speed != 0.0)
            Status.ForgetTrackProblem();
        Navigation.Advance(distance);
        _arrivalMusic.Tick();
    }

    internal bool Reach(EdgePoint point, TrackNode to)
    {
        if (point is StationPoint station)
            return Navigation.Destination == station && station.CanApproachFrom(to) && Arrive(station);
        if (point is ObserverPoint observer)
            Observers.Meet(observer);
        if (point is not SignalBoundary signal)
            return false;
        if (Navigation.IsWaitingFor(signal))
        {
            Engine.Speed = 0.0;
            Navigation.ReachSignal();
            return true;
        }

        long id = signal.GetGroup(to);
        if (Railway.FindGroup(id) is not { } group)
            return false;
        if (Runner.IsPaused && group.IsOccupiedUnless(this))
            TrainDrivers.AwardRedSignal(this);
        group.Reserve(signal);
        Sections.Occupy(id, signal.Id);
        return false;
    }

    internal void Leave(EdgePoint point, TrackNode from)
    {
        if (point is SignalBoundary signal)
            Sections.Leave(signal.GetGroup(from));
        else if (point is ObserverPoint observer)
            Observers.Leave(observer);
    }

    internal void Approach(double strength)
    {
        if (Math.Abs(Engine.TargetSpeed - Engine.Speed) < 1.0E-5)
            return;
        if (IsDriven)
            LeaveStation();
        Engine.Approach(strength);
    }

    internal void StayAt(StationPoint station) => StationId = station.Id;

    internal void LeaveStation()
    {
        Station?.Release(this);
        StationId = 0L;
    }

    internal void Describe(string name, int look)
    {
        if (!string.IsNullOrWhiteSpace(name))
            Name = name.Trim();
        if (look is >= 0 and < TrainLooks.Count)
            Look = look;
        Railway.Feed?.DescribeTrain(this);
        Railway.MarkChanged();
    }

    internal void ShowSchedule(bool isScheduled)
    {
        IsScheduled = isScheduled;
        Railway.Feed?.DescribeTrain(this);
        Railway.MarkChanged();
    }

    internal int CountPlayers()
    {
        int count = 0;
        foreach (Carriage carriage in Carriages)
            foreach (CarriagePresence presence in carriage.Presences)
                count += presence.Body?.CountPlayers() ?? 0;
        return count;
    }

    internal void TakeControl()
    {
        Runner.Pause();
        Navigation.Cancel();
        Navigation.ForgetSignal();
    }

    internal void Unstall()
    {
        Engine.ForgetStall();
        foreach (Carriage carriage in Carriages)
        {
            carriage.IsStalled = false;
            carriage.Contraption.Unstall();
        }
    }

    internal void Crash()
    {
        Navigation.Cancel();
        if (IsDerailed)
            return;
        Engine.Speed = -Math.Clamp(Engine.Speed, -FastestCrash, FastestCrash);
        IsDerailed = true;
        Graph = null;
        Status.Crash();
        TrainAwards.GiveCrash(this);
    }

    internal bool IsWithin(TrackGraph part)
    {
        foreach (TravellingPoint wheel in GetWheels())
            if (wheel.Edge != null)
                return part.FindNode(wheel.From.Location) != null;
        return false;
    }

    internal bool IsOn(TrackNode node)
    {
        foreach (Carriage carriage in Carriages)
            if (IsOn(carriage.LeadingBogey, node) || IsOn(carriage.TrailingBogey, node))
                return true;
        return false;
    }

    internal bool IsOn(TrackEdge edge)
    {
        foreach (Carriage carriage in Carriages)
            if (carriage.LeadingBogey.Leading.Edge == edge || carriage.LeadingBogey.Trailing.Edge == edge ||
                carriage.TrailingBogey.Leading.Edge == edge || carriage.TrailingBogey.Trailing.Edge == edge)
                return true;
        return false;
    }

    internal IEnumerable<TravellingPoint> GetWheels()
    {
        foreach (Carriage carriage in Carriages)
        {
            yield return carriage.LeadingBogey.Leading;
            yield return carriage.LeadingBogey.Trailing;
            if (!carriage.HasTwoBogeys)
                continue;
            yield return carriage.TrailingBogey.Leading;
            yield return carriage.TrailingBogey.Trailing;
        }
    }

    internal void LoseTrack()
    {
        Navigation.Cancel();
        _return.Remember();
        Graph = null;
    }

    internal void FollowTrack(TrackGraph graph)
    {
        Graph = graph;
        foreach (TravellingPoint wheel in GetWheels())
            if (wheel.Edge != null && graph.FindEdge(wheel.Edge.Ends) is { } edge && edge != wheel.Edge)
                wheel.MoveTo(edge, wheel.Position);
    }

    internal void ReturnToTrack(TrackGraph graph)
    {
        Graph = graph;
        if (IsDerailed)
            Status.ReturnToTrack();
        IsDerailed = false;
        Station?.ReserveFor(this);
        Sections.IsOutdated = true;
    }

    internal void Settle(TrackGraph graph)
    {
        LeaveStation();
        Navigation.Cancel();
        Navigation.ForgetSignal();
        Unstall();
        Engine.Speed = 0.0;
        Waiting = null;
        _return.Forget();
        Status.ReturnToTrack();
        ReturnToTrack(graph);
        Sections.FindOccupied();
        foreach (Carriage carriage in Carriages)
            CarriageAnchors.Update(carriage);
        Railway.MarkChanged();
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(IdTag, Id);
        if (Owner != null)
            tag.PutString(OwnerTag, Owner);
        if (Graph != null)
            tag.PutLong(GraphTag, Graph.Id);
        var carriages = new ListTag();
        foreach (Carriage carriage in Carriages)
            carriages.Add(carriage.Save());
        tag.Put(CarriagesTag, carriages);
        tag.PutIntArray(SpacingsTag, Spacings);
        tag.PutBoolean(DoubleEndedTag, IsDoubleEnded);
        tag.PutString(NameTag, Name);
        tag.PutInt(LookTag, Look);
        tag.PutInt(ColorTag, MapColor);
        tag.PutLong(StationTag, StationId);
        tag.PutBoolean(BackwardsTag, IsBackwards);
        tag.PutBoolean(DerailedTag, IsDerailed);
        Engine.Save(tag);
        Sections.Save(tag);
        _return.Save(tag);
        tag.Put(NavigationTag, Navigation.Save());
        tag.Put(RunnerTag, Runner.Save());
        return tag;
    }

    internal static Train Load(Railway railway, CompoundTag tag)
    {
        TrackGraph graph = tag.Contains(GraphTag) ? railway.FindGraph(tag.GetLong(GraphTag)) : null;
        var carriages = new List<Carriage>();
        ListTag saved = tag.GetList(CarriagesTag, Tag.TagCompound);
        for (int i = 0; i < saved.Size(); i++)
        {
            if (Carriage.Load(saved.GetCompound(i), graph) is not { } carriage)
                return null;
            carriages.Add(carriage);
        }

        if (carriages.Count == 0)
            return null;
        var train = new Train(railway, tag.GetLong(IdTag), tag.Contains(OwnerTag) ? tag.GetString(OwnerTag) : null,
            carriages, tag.GetIntArray(SpacingsTag), tag.GetBoolean(DoubleEndedTag))
        {
            Graph = graph,
            Name = tag.GetString(NameTag),
            Look = tag.GetInt(LookTag),
            MapColor = tag.GetInt(ColorTag),
            StationId = tag.GetLong(StationTag),
            IsBackwards = tag.GetBoolean(BackwardsTag),
            IsDerailed = tag.GetBoolean(DerailedTag)
        };
        train.Engine.Load(tag);
        train.Sections.Load(tag);
        train._return.Load(tag);
        train.Navigation.Load(tag.GetCompound(NavigationTag));
        train.Runner.Load(tag.GetCompound(RunnerTag));
        train.IsScheduled = train.Runner.Schedule != null;
        train.Station?.ReserveFor(train);
        return train;
    }

    private static bool IsOn(TrainBogey bogey, TrackNode node)
    {
        return IsOn(bogey.Leading, node) || IsOn(bogey.Trailing, node);
    }

    private static bool IsOn(TravellingPoint wheel, TrackNode node)
    {
        return wheel.Edge != null && (wheel.From == node || wheel.To == node);
    }

    private static double MeasureCoupling(Carriage front, Carriage back, int spacing)
    {
        if (front.TrailingPoint.Edge == null || back.LeadingPoint.Edge == null)
            return 0.0;
        int dimension = back.LeadingPoint.From.Location.Dimension;
        if (dimension != front.TrailingPoint.From.Location.Dimension ||
            back.FindPresence(dimension)?.LeadingAnchor is not { } leading ||
            front.FindPresence(dimension)?.TrailingAnchor is not { } trailing)
            return 0.0;
        return spacing - (leading - trailing).Length;
    }

    private void FindDrivers()
    {
        foreach (Carriage carriage in Carriages)
            carriage.FindDrivers();
    }

    private void SlowDown()
    {
        if (!IsDriven && Navigation.Destination == null && Engine.Speed != 0.0)
            Engine.Coast();
        IsDriven = false;
        if (IsDerailed)
            Engine.Drag();
    }

    private double MeasureCouplings(out bool isStalled)
    {
        double highest = 0.0;
        isStalled = false;
        for (int i = 0; i < Carriages.Count; i++)
        {
            if (i > 0)
            {
                _tensions[i - 1] = MeasureCoupling(Carriages[i - 1], Carriages[i], Spacings[i - 1]);
                highest = Math.Max(highest, Math.Abs(_tensions[i - 1]));
            }

            isStalled |= Carriages[i].IsStalled;
        }

        if (isStalled)
            Engine.Stall();
        return highest;
    }

    private double MoveCarriages(double distance, ref double stretch, out bool isBlocked)
    {
        isBlocked = false;
        bool isNearStation = Navigation.Distance < NearStation;
        double leading = isNearStation ? 0.75 : 0.5;
        double trailing = isNearStation ? 0.0 : 0.125;
        bool isReversed = Engine.Speed < 0.0;
        for (int step = 0; step < Carriages.Count; step++)
        {
            int i = isReversed ? Carriages.Count - 1 - step : step;
            Carriage carriage = Carriages[i];
            bool isFirst = i == 0;
            bool isLast = i == Carriages.Count - 1;
            double pull = 0.0;
            if (!isFirst)
                pull -= _tensions[i - 1] * (isReversed ? trailing : leading);
            if (!isLast)
                pull += _tensions[i] * (isReversed ? leading : trailing);
            double moved = carriage.Travel(distance + (IsDerailed ? 0.0 : pull),
                isFirst ? null : Carriages[i - 1].TrailingPoint, isLast ? null : Carriages[i + 1].LeadingPoint,
                isFirst, isLast);
            isBlocked |= carriage.IsBlocked;
            stretch = Math.Max(stretch, Math.Max(carriage.Stretch,
                Math.Max(carriage.LeadingBogey.Stretch, carriage.TrailingBogey.Stretch)));
            if (step > 0)
                continue;
            distance = moved;
            TrainCollision.Check(this, carriage);
            if (Graph == null)
                break;
        }

        return distance;
    }

    private void Halt(string problem)
    {
        Engine.Speed = 0.0;
        Navigation.Cancel();
        Status.LeaveTrack(problem);
    }

    private void Derail()
    {
        Halt("coupling_stress");
        IsDerailed = true;
    }

    private bool Arrive(StationPoint station)
    {
        Engine.Speed = 0.0;
        Navigation.Arrive();
        StayAt(station);
        Sections.ForgetReserved();
        Runner.Arrive();
        ExchangeMail(station);
        return true;
    }

    private void ExchangeMail(StationPoint station)
    {
        station.ExchangeMail(this);
        _untilMail = MailInterval;
    }
}
