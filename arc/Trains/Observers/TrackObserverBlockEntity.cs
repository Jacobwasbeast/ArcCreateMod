using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Logistics.Filters;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Observers;

public sealed class TrackObserverBlockEntity : BlockEntity, ITickable, IFiltered, ITrackTargeting, IMovedBlockEntity
{
    private const float SlotDepth = 15.5f;

    private readonly TrackTarget _target;

    public TrackObserverBlockEntity()
    {
        _target = new TrackTarget(this, EdgePointKind.Observer, Publish);
    }

    BlockPos ITrackTargeting.Pos => Pos;
    Level ITrackTargeting.Level => Level;
    TrackTarget ITrackTargeting.Target => _target;

    internal TrackTarget Target => _target;
    internal ItemFilter Filter { get; } = new("Filter");
    internal Train PassingTrain => Point is { } point ? Railway.Server.Trains.Find(point.TrainId) : null;
    private ObserverPoint Point => _target.Point as ObserverPoint;

    public override ulong GetType() => CreateObservers.ObserverType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new TrackObserverBlockEntity();
        Clone(copy);
        copy._target.CopyFrom(_target);
        copy.Filter.Set(Filter.Item);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        _target.Tick();
        BlockState state = Level.GetBlockState(Pos);
        bool isActive = Point is { IsActive: true };
        if (state.GetBlock() is not TrackObserverBlock || TrackObserverBlock.IsPowered(state) == isActive)
            return;
        Level.SetBlock(Pos, TrackObserverBlock.SetPowered(state, isActive), Block.UpdateAll, false);
        DisplayLinkBlock.Notify(Level, Pos);
    }

    FilterSlot? IFiltered.FindFilterSlot(Direction side)
    {
        return side == Direction.UP ? FilterSlot.Centred(side, SlotDepth, Direction.North) : null;
    }

    ItemFilter IFiltered.FindFilter(Direction side) => Filter;

    void IFiltered.OnFilterChanged()
    {
        Point?.ChangeFilter(Filter.Item);
        Publish();
    }

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform) => _target.Turn(transform);

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag) => Write(tag);

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag) => base.Save(Write(tag));

    private void Publish()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    private CompoundTag Write(CompoundTag tag)
    {
        _target.Save(tag);
        Filter.Save(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        _target.Load(tag);
        Filter.Load(tag);
    }
}
