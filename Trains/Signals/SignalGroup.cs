using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Signals;

internal sealed class SignalGroup
{
    internal const int ColorCount = 9;

    private const int LastColor = ColorCount - 1;
    private const string IdTag = "Id";
    private const string ColorTag = "Color";
    private const string OwnTag = "Own";
    private const string CrossingsTag = "Crossings";
    private const string CrossedTag = "Group";

    private readonly Railway _railway;
    private readonly Dictionary<long, long> _crossings = new();
    private readonly HashSet<long> _adjacent = new();
    private readonly HashSet<SignalGroup> _joined = new();

    internal SignalGroup(Railway railway, long id, bool belongsToGraph)
    {
        _railway = railway;
        Id = id;
        BelongsToGraph = belongsToGraph;
    }

    internal long Id { get; }
    internal bool BelongsToGraph { get; }
    internal int Color { get; set; }
    internal SignalBoundary Reserver { get; private set; }
    internal HashSet<Train> Trains { get; } = new();

    private HashSet<SignalGroup> Joined
    {
        get
        {
            if (_joined.Count == 0)
                Collect(_joined);
            return _joined;
        }
    }

    internal bool IsOccupiedUnless(SignalBoundary signal)
    {
        foreach (SignalGroup group in Joined)
            if (group.Trains.Count > 0 || group.Reserver != null && group.Reserver != signal)
                return true;
        return false;
    }

    internal bool IsOccupiedUnless(Train train)
    {
        foreach (SignalGroup group in Joined)
            if (group.Reserver != null || group.Trains.Count > 1 ||
                group.Trains.Count == 1 && !group.Trains.Contains(train))
                return true;
        return false;
    }

    internal void Reserve(SignalBoundary signal) => Reserver = signal;

    internal void Clear()
    {
        Reserver = null;
        Trains.Clear();
    }

    internal void AddCrossing(long crossing, long group)
    {
        _crossings[crossing] = group;
        ForgetJoined();
        ChooseColor();
    }

    internal void RemoveCrossing(long crossing)
    {
        ForgetJoined();
        if (_crossings.Remove(crossing, out long other))
            _railway.FindGroup(other)?._crossings.Remove(crossing);
        ChooseColor();
    }

    internal void AddAdjacent(long group) => _adjacent.Add(group);

    internal void RemoveAdjacent(long group) => _adjacent.Remove(group);

    internal void ChooseColor()
    {
        int taken = 0;
        foreach (SignalGroup group in Joined)
            foreach (long id in group._adjacent)
                if (_railway.FindGroup(id) is { } other && other.Color != LastColor && !Joined.Contains(other))
                    taken |= 1 << other.Color;
        int color = 0;
        while (color < LastColor && (taken & 1 << color) != 0)
            color++;
        if (color == Color)
            return;
        foreach (SignalGroup group in Joined)
        {
            group.Color = color;
            _railway.Feed?.ShowGroup(group);
        }

        _railway.MarkChanged();
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutLong(IdTag, Id);
        tag.PutInt(ColorTag, Color);
        tag.PutBoolean(OwnTag, BelongsToGraph);
        var crossings = new ListTag();
        foreach ((long crossing, long group) in _crossings)
        {
            var entry = new CompoundTag();
            entry.PutLong(IdTag, crossing);
            entry.PutLong(CrossedTag, group);
            crossings.Add(entry);
        }

        tag.Put(CrossingsTag, crossings);
        return tag;
    }

    internal static SignalGroup Load(Railway railway, CompoundTag tag)
    {
        var group = new SignalGroup(railway, tag.GetLong(IdTag), tag.GetBoolean(OwnTag))
        {
            Color = tag.GetInt(ColorTag)
        };
        ListTag crossings = tag.GetList(CrossingsTag, Tag.TagCompound);
        for (int i = 0; i < crossings.Size(); i++)
        {
            CompoundTag entry = crossings.GetCompound(i);
            group._crossings[entry.GetLong(IdTag)] = entry.GetLong(CrossedTag);
        }

        return group;
    }

    private void ForgetJoined()
    {
        var joined = new HashSet<SignalGroup>();
        Collect(joined);
        foreach (SignalGroup group in joined)
            group._joined.Clear();
    }

    private void Collect(HashSet<SignalGroup> joined)
    {
        if (!joined.Add(this))
            return;
        foreach (long id in _crossings.Values)
            _railway.FindGroup(id)?.Collect(joined);
    }
}
