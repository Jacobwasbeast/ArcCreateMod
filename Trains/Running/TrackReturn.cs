using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class TrackReturn
{
    private const string WheelsTag = "MigratingPoints";
    private const int Cooldown = 40;

    private readonly Train _train;
    private readonly List<LostWheel> _wheels = new();
    private int _ticksToWait;

    internal TrackReturn(Train train)
    {
        _train = train;
    }

    internal void Remember()
    {
        _wheels.Clear();
        foreach (TravellingPoint wheel in _train.GetWheels())
            if (wheel.Edge != null)
                _wheels.Add(LostWheel.Of(wheel));
    }

    internal void Forget() => _wheels.Clear();

    internal void Tick()
    {
        if (_wheels.Count == 0)
            return;
        if (_ticksToWait > 0)
        {
            _ticksToWait--;
            return;
        }

        foreach (TrackGraph graph in _train.Railway.Graphs)
        {
            if (FindSpots(graph) is not { } spots)
                continue;
            int index = 0;
            foreach (TravellingPoint wheel in _train.GetWheels())
            {
                (TrackEdge edge, double position) = spots[index++];
                wheel.MoveTo(edge, position);
            }

            _wheels.Clear();
            _train.ReturnToTrack(graph);
            return;
        }

        _ticksToWait = Cooldown;
        _train.Status.LeaveTrack("track_missing");
        _train.IsDerailed = true;
    }

    internal void Save(CompoundTag tag)
    {
        var wheels = new ListTag();
        foreach (LostWheel wheel in _wheels)
            wheels.Add(wheel.Save());
        tag.Put(WheelsTag, wheels);
    }

    internal void Load(CompoundTag tag)
    {
        ListTag wheels = tag.GetList(WheelsTag, Tag.TagCompound);
        for (int i = 0; i < wheels.Size(); i++)
            _wheels.Add(LostWheel.Load(wheels.GetCompound(i)));
    }

    private List<(TrackEdge Edge, double Position)> FindSpots(TrackGraph graph)
    {
        var spots = new List<(TrackEdge, double)>();
        foreach (LostWheel wheel in _wheels)
        {
            if (wheel.Find(graph) is not { } spot)
                return null;
            spots.Add(spot);
        }

        return spots;
    }
}
