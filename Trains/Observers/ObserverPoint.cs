using ArcCreate.Logistics.Filters;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Observers;

internal sealed class ObserverPoint : BlockEdgePoint
{
    private const string TicksTag = "Activated";
    private const string TrainTag = "TrainId";
    private const int KeepTicks = 8;

    private int _ticks;

    internal override EdgePointKind Kind => EdgePointKind.Observer;
    internal ItemFilter Filter { get; } = new("Filter");
    internal long TrainId { get; private set; }
    internal bool IsActive => _ticks > 0;

    internal void Notice(Train train)
    {
        _ticks = KeepTicks;
        TrainId = train.Id;
    }

    internal void ChangeFilter(ItemInstance item)
    {
        Filter.Set(item);
        Railway railway = Railway.Server;
        if (railway.FindGraphOf(this) is { } graph && graph.FindEdge(Ends) is { } edge)
            railway.Trains.NoticeSignals(graph, edge);
        railway.MarkChanged();
    }

    internal override void Attach(ITrackTargeting block, bool isForward)
    {
        base.Attach(block, isForward);
        if (block is TrackObserverBlockEntity observer)
            Filter.Set(observer.Filter.Item);
    }

    internal override void Tick(TrackGraph graph, bool isBeforeTrains)
    {
        if (_ticks > 0)
            _ticks--;
        if (_ticks == 0)
            TrainId = 0L;
    }

    internal override void Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(TicksTag, _ticks);
        tag.PutLong(TrainTag, TrainId);
        Filter.Save(tag);
    }

    internal override void LoadSettings(CompoundTag tag)
    {
        _ticks = tag.GetInt(TicksTag);
        TrainId = tag.GetLong(TrainTag);
        Filter.Load(tag);
    }
}
