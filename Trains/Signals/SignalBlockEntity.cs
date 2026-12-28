using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Signals;

public sealed class SignalBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, ITrackTargeting,
    IMovedBlockEntity
{
    private const string StateTag = "State";
    private const string MarkerTag = "Overlay";
    private const string PowerTag = "Power";
    private const int EntryDelay = 15;
    private const double ViewDistance = 128.0;

    private readonly TrackTarget _target;
    private int _redDelay;

    public SignalBlockEntity()
    {
        _target = new TrackTarget(this, EdgePointKind.Signal, Publish);
    }

    BlockPos ITrackTargeting.Pos => Pos;
    Level ITrackTargeting.Level => Level;
    TrackTarget ITrackTargeting.Target => _target;

    internal TrackTarget Target => _target;
    internal SignalBoundary Boundary => _target.Point as SignalBoundary;
    internal SignalState State { get; private set; }
    internal SignalMarker Marker { get; private set; }
    internal bool IsForced { get; private set; }
    internal SignalMode Mode => SignalBlock.GetMode(Level.GetBlockState(Pos));

    internal static void ShowState(CompoundTag tag, SignalState state) => tag.PutByte(StateTag, (byte)state);

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    public override ulong GetType() => CreateSignals.SignalType.GetGameType();

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        _target.Tick();
        if (Boundary is not { } boundary)
        {
            Show(SignalState.Invalid, SignalMarker.Single);
            return;
        }

        BlockState state = Level.GetBlockState(Pos);
        if (SignalBlock.IsPowered(state) != IsForced)
        {
            IsForced = !IsForced;
            boundary.SetForced(Pos, IsForced);
            Publish();
        }

        if (boundary.GetMode(Pos) != SignalBlock.GetMode(state))
            Level.SetBlock(Pos, SignalBlock.SetMode(state, boundary.GetMode(Pos)), Block.UpdateAll, false);
        Show(boundary.GetState(Pos), boundary.GetMarker(Pos));
    }

    public override BlockEntity Clone()
    {
        var copy = new SignalBlockEntity { State = State, Marker = Marker, IsForced = IsForced };
        Clone(copy);
        copy._target.CopyFrom(_target);
        return copy;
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

    private void Show(SignalState state, SignalMarker marker)
    {
        if (_redDelay > 0)
            _redDelay--;
        bool isNewState = State != state && (state != SignalState.Red || _redDelay == 0);
        if (!isNewState && Marker == marker)
            return;
        Marker = marker;
        if (isNewState)
        {
            State = state;
            _redDelay = state is SignalState.Green or SignalState.Yellow ? EntryDelay : 0;
        }

        Publish();
    }

    private void Publish()
    {
        Level.BlockEntityChanged(Pos, this);
        Level.UpdateNeighbourForOutputSignal(Pos, Level.GetBlockState(Pos).GetBlock());
        this.Sync();
    }

    private CompoundTag Write(CompoundTag tag)
    {
        tag.PutByte(StateTag, (byte)State);
        tag.PutByte(MarkerTag, (byte)Marker);
        tag.PutBoolean(PowerTag, IsForced);
        _target.Save(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        State = (SignalState)tag.GetByte(StateTag);
        Marker = (SignalMarker)tag.GetByte(MarkerTag);
        IsForced = tag.GetBoolean(PowerTag);
        _target.Load(tag);
    }
}
