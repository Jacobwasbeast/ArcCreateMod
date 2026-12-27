using System.Collections.Generic;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Observers;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Travel;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Running;

internal sealed class TrainSections
{
    private const string OccupiedTag = "SignalBlocks";
    private const string ReservedTag = "ReservedSignalBlocks";
    private const string OutdatedTag = "UpdateSignals";
    private const string IdTag = "Id";
    private const string BoundaryTag = "Boundary";
    private const long NoBoundary = 0L;

    private readonly Train _train;
    private readonly Dictionary<long, long> _occupied = new();
    private readonly HashSet<long> _reserved = new();
    private readonly List<long> _missing = new();

    internal TrainSections(Train train)
    {
        _train = train;
    }

    internal bool IsOutdated { get; set; }
    internal bool HasReserved => _reserved.Count > 0;

    internal void Reserve(long group) => _reserved.Add(group);

    internal void ForgetReserved() => _reserved.Clear();

    internal void Occupy(long group, long boundary)
    {
        _reserved.Remove(group);
        _occupied[group] = boundary;
    }

    internal void Leave(long group) => _occupied.Remove(group);

    internal void Tick()
    {
        if (_train.Graph != null && IsOutdated)
        {
            IsOutdated = false;
            FindOccupied();
        }

        foreach (long id in _occupied.Keys)
            Join(id);
        foreach (long id in _missing)
            _occupied.Remove(id);
        _missing.Clear();
        if (_train.Graph == null)
            return;
        foreach (long id in _reserved)
            Join(id);
        foreach (long id in _missing)
            _reserved.Remove(id);
        _missing.Clear();
    }

    internal void FindOccupied()
    {
        TravellingPoint last = _train.Carriages[^1].TrailingPoint;
        if (last.Edge == null)
            return;
        _occupied.Clear();
        _reserved.Clear();
        _train.Observers.Forget();
        long first = last.Edge.Data.GetGroupAt(_train.Graph, last.Position);
        var finder = new SectionFinder(this, last);
        finder.Meet(_train.Railway, first);
        for (int i = _train.Carriages.Count - 1; i >= 0; i--)
        {
            Carriage carriage = _train.Carriages[i];
            double spacing = i == _train.Carriages.Count - 1 ? 0.0 : _train.Spacings[i] - TrainBogey.WheelSpacing;
            finder.Follow(carriage.TrailingBogey, spacing);
            if (carriage.HasTwoBogeys)
                finder.Follow(carriage.LeadingBogey, carriage.Spacing - TrainBogey.WheelSpacing);
        }
    }

    internal void Save(CompoundTag tag)
    {
        var occupied = new ListTag();
        foreach ((long group, long boundary) in _occupied)
        {
            var entry = new CompoundTag();
            entry.PutLong(IdTag, group);
            entry.PutLong(BoundaryTag, boundary);
            occupied.Add(entry);
        }

        var reserved = new ListTag();
        foreach (long group in _reserved)
            reserved.Add(new LongTag(group));
        tag.Put(OccupiedTag, occupied);
        tag.Put(ReservedTag, reserved);
        tag.PutBoolean(OutdatedTag, IsOutdated);
    }

    internal void Load(CompoundTag tag)
    {
        ListTag occupied = tag.GetList(OccupiedTag, Tag.TagCompound);
        for (int i = 0; i < occupied.Size(); i++)
        {
            CompoundTag entry = occupied.GetCompound(i);
            _occupied[entry.GetLong(IdTag)] = entry.GetLong(BoundaryTag);
        }

        ListTag reserved = tag.GetList(ReservedTag, Tag.TagLong);
        for (int i = 0; i < reserved.Size(); i++)
            _reserved.Add(((LongTag)reserved.Get(i)).GetAsLong());
        IsOutdated = tag.GetBoolean(OutdatedTag);
    }

    private void Join(long id)
    {
        if (_train.Railway.FindGroup(id) is { } group)
            group.Trains.Add(_train);
        else
            _missing.Add(id);
    }

    private sealed class SectionFinder : TravelGuide
    {
        private readonly TrainSections _sections;
        private readonly TravellingPoint _scout = new();
        private TravellingPoint _leader;
        private long _last;

        internal SectionFinder(TrainSections sections, TravellingPoint start)
        {
            _sections = sections;
            _scout.MoveTo(start);
        }

        internal void Follow(TrainBogey bogey, double spacing)
        {
            _leader = bogey.Trailing;
            _scout.Travel(spacing, this);
            _leader = bogey.Leading;
            _scout.Travel(TrainBogey.WheelSpacing, this);
        }

        internal void Meet(Railway railway, long group)
        {
            if (group == _last || railway.FindGroup(group) == null)
                return;
            _sections.Occupy(group, NoBoundary);
            _last = group;
        }

        internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
        {
            return PointFollowing.Choose(_leader, choices, isForward);
        }

        internal override bool StopsAt(double distance, EdgePoint point, TrackNode from, TrackNode to)
        {
            if (point is ObserverPoint observer)
                _sections._train.Observers.Meet(observer);
            if (point is not SignalBoundary signal)
                return false;
            Meet(_sections._train.Railway, signal.GetGroup(from));
            Meet(_sections._train.Railway, signal.GetGroup(to));
            return false;
        }
    }
}
