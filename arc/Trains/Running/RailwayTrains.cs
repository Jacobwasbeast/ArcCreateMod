using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Schedules;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class RailwayTrains
{
    private readonly Railway _railway;
    private readonly Dictionary<long, Train> _trains = new();
    private readonly List<Train> _waiting = new();
    private readonly List<Train> _moving = new();
    private readonly List<Train> _switching = new();

    internal RailwayTrains(Railway railway)
    {
        _railway = railway;
        Timetable = new Timetable(this);
    }

    internal Dictionary<long, Train>.ValueCollection All => _trains.Values;
    internal Timetable Timetable { get; }

    internal Train Find(long id) => _trains.GetValueOrDefault(id);

    internal void Add(Train train)
    {
        _trains[train.Id] = train;
        _moving.Add(train);
        _railway.Feed?.AddTrain(train);
        _railway.MarkChanged();
    }

    internal void Remove(long id)
    {
        if (!_trains.Remove(id, out Train train))
            return;
        _waiting.Remove(train);
        _moving.Remove(train);
        train.Navigation.Cancel();
        train.LeaveStation();
        _railway.Feed?.RemoveTrain(train);
        _railway.MarkChanged();
    }

    internal void Tick()
    {
        Timetable.Tick();
        if (_trains.Count == 0)
            return;
        foreach (Train train in _waiting)
            train.Prepare();
        foreach (Train train in _moving)
            train.Prepare();
        Tick(_waiting, _moving, false);
        Tick(_moving, _waiting, true);
        _railway.MarkChanged();
    }

    internal void LoseNode(TrackGraph graph, TrackNode node)
    {
        foreach (Train train in _trains.Values)
            if (train.Graph == graph && train.IsOn(node))
                train.LoseTrack();
    }

    internal void Follow(TrackGraph from, TrackGraph to)
    {
        foreach (Train train in _trains.Values)
            if (train.Graph == from)
                train.FollowTrack(to);
    }

    internal void FollowPart(TrackGraph graph, TrackGraph part)
    {
        foreach (Train train in _trains.Values)
            if (train.Graph == graph && train.IsWithin(part))
                train.FollowTrack(part);
    }

    internal void NoticeSignals(TrackGraph graph, TrackEdge edge)
    {
        foreach (Train train in _trains.Values)
            if (train.Graph == graph && !train.Sections.IsOutdated && (train.IsOn(edge) || train.IsOn(edge.Opposite)))
                train.Sections.IsOutdated = true;
    }

    internal ListTag Save()
    {
        var trains = new ListTag();
        foreach (Train train in _trains.Values)
            trains.Add(train.Save());
        return trains;
    }

    internal void Load(ListTag trains)
    {
        for (int i = 0; i < trains.Size(); i++)
            if (Train.Load(_railway, trains.GetCompound(i)) is { } train)
                Add(train);
    }

    private void Tick(List<Train> trains, List<Train> others, bool isWaitingList)
    {
        foreach (Train train in trains)
        {
            train.Tick();
            if (train.Navigation.IsWaiting == isWaitingList)
                _switching.Add(train);
        }

        foreach (Train train in _switching)
        {
            trains.Remove(train);
            others.Add(train);
        }

        _switching.Clear();
    }
}
