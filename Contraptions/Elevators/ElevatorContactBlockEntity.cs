using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Decoration.Doors;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Elevators;

public sealed class ElevatorContactBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable
{
    private const string ShortNameTag = "ShortName";
    private const string LongNameTag = "LongName";
    private const string ShownFloorTag = "LastReportedCurrentFloor";
    private const string DoorsTag = "DoorControl";
    private const string ReachedTag = "Activate";
    private const string TargetTag = "ColumnTarget";
    private const string ActiveTag = "ColumnActive";

    private ColumnCoords? _joined;
    private int? _savedTarget;
    private bool _isColumnActive;
    private bool _isReached;

    internal string ShortName { get; private set; } = "";
    internal string LongName { get; private set; } = "";
    internal string ShownFloor { get; private set; } = "";
    internal DoorControl Doors { get; private set; }
    internal bool IsNamed => !string.IsNullOrWhiteSpace(ShortName);

    private ElevatorColumn Column => _joined is { } coords ? ElevatorColumns.Find(Level, coords) : null;

    public override ulong GetType() => CreateElevators.ContactType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ElevatorContactBlockEntity
        {
            ShortName = ShortName, LongName = LongName, ShownFloor = ShownFloor, Doors = Doors
        };
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not ElevatorContactBlock)
            return;
        Direction side = TurnableBlock.FacingOf(state);
        if (_joined?.Side != side)
            Join(new ColumnCoords(Pos.X, Pos.Z, side));
    }

    private void Join(ColumnCoords coords)
    {
        Leave();
        _joined = coords;
        ElevatorColumn column = ElevatorColumns.GetOrCreate(Level, coords);
        column.Add(Pos.Y);
        if (_savedTarget is int target)
        {
            _savedTarget = null;
            column.SetTarget(target);
            column.SetActive(_isColumnActive);
        }

        if (!IsNamed)
            FloorNaming.Fill(column);
    }

    internal void Leave()
    {
        ElevatorColumn column = Column;
        _joined = null;
        if (column == null)
            return;
        _savedTarget = column.Target;
        _isColumnActive = column.IsActive;
        column.Remove(Pos.Y);
    }

    public override void SetRemoved()
    {
        Leave();
        base.SetRemoved();
    }

    internal void Rename(string shortName, string longName)
    {
        if (ShortName == shortName && LongName == longName)
            return;
        ShortName = shortName;
        LongName = longName;
        Column?.MarkRenamed();
        ShowChange();
    }

    internal void ForgetName() => ShortName = "";

    internal void SetDoors(DoorControl doors)
    {
        if (Doors == doors)
            return;
        Doors = doors;
        ShowChange();
    }

    internal void ShowFloor(string floor)
    {
        if (ShownFloor == floor)
            return;
        ShownFloor = floor;
        Level.BlockEntityChanged(Pos, this);
        DisplayLinkBlock.Notify(Level, Pos);
    }

    internal void MarkReached()
    {
        _isReached = true;
        Level.BlockEntityChanged(Pos, this);
    }

    internal bool TakeReached()
    {
        bool isReached = _isReached;
        _isReached = false;
        return isReached;
    }

    private void ShowChange()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        FromClientTag(tag);
        ShownFloor = tag.GetString(ShownFloorTag);
        _isReached = tag.GetBoolean(ReachedTag);
        _savedTarget = tag.Contains(TargetTag) ? tag.GetInt(TargetTag) : null;
        _isColumnActive = tag.GetBoolean(ActiveTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        ToClientTag(tag);
        tag.PutString(ShownFloorTag, ShownFloor);
        tag.PutBoolean(ReachedTag, _isReached);
        ElevatorColumn column = Column;
        if ((column == null ? _savedTarget : column.Target) is int target)
            tag.PutInt(TargetTag, target);
        tag.PutBoolean(ActiveTag, column?.IsActive ?? _isColumnActive);
        return tag;
    }

    public void FromClientTag(CompoundTag tag)
    {
        ShortName = tag.GetString(ShortNameTag);
        LongName = tag.GetString(LongNameTag);
        Doors = DoorControls.FromIndex(tag.GetByte(DoorsTag));
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        tag.PutString(ShortNameTag, ShortName);
        tag.PutString(LongNameTag, LongName);
        tag.PutByte(DoorsTag, (byte)Doors);
        return tag;
    }
}
