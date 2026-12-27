using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Contraptions;
using ArcCreate.Decoration.Doors;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Trains.Stations;

public sealed class StationBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, ITrackTargeting,
    IMovedBlockEntity
{
    private const string TrainTag = "ImminentTrain";
    private const string PresentTag = "TrainPresent";
    private const string DisassemblyTag = "TrainCanDisassemble";
    private const string BackwardsTag = "TrainBackwards";
    private const string FailedTag = "FailedCarriageIndex";
    private const string DoorsTag = "DoorControl";
    private const string LastNameTag = "PrevTrainName";
    private const string LastColorTag = "PrevTrainColor";
    private const double ViewDistance = 192.0;

    private readonly TrackTarget _target;
    private string _lastName;
    private int _lastColor;

    public StationBlockEntity()
    {
        _target = new TrackTarget(this, EdgePointKind.Station, Publish);
    }

    BlockPos ITrackTargeting.Pos => Pos;
    Level ITrackTargeting.Level => Level;
    TrackTarget ITrackTargeting.Target => _target;

    internal TrackTarget Target => _target;
    internal StationPoint Station => _target.Point as StationPoint;
    internal StationStatus Status { get; private set; }
    internal DoorControl Doors { get; private set; }
    internal AssemblyException Error { get; private set; }
    internal int FailedCarriage { get; private set; }
    internal StationFlag Flag { get; } = new();
    internal bool IsAssembling => StationBlock.IsAssembling(Level.GetBlockState(Pos));

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    public override ulong GetType() => CreateStations.StationType.GetGameType();

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Flag.Tick(Level, Pos, Status.IsPresent || IsAssembling);
            return;
        }
        _target.Tick();
        if (Station is not { } station)
            return;
        Train train = station.ImminentTrain;
        bool isPresent = train != null && train.Station == station;
        var status = new StationStatus(train?.Id ?? 0L, isPresent, isPresent && train.CanDisassemble,
            train is { IsBackwards: true });
        if (status == Status)
            return;
        Status = status;
        Publish();
    }

    internal AssemblyArea FindArea() => AssemblyArea.Find(_target, Level);

    internal bool StartAssembling()
    {
        if (IsAssembling || Station is not { } station || FindArea() is not { } area)
            return false;
        if (station.PresentTrain is { } train)
            Disassemble(train, area);
        if (!ShowAssembling(true))
            return true;
        foreach (Train other in new List<Train>(Railway.Server.Trains.All))
            if (other.Navigation.Destination == station)
                other.Navigation.Start(other.Navigation.FindRoute(new[] { station }, null));
        return true;
    }

    internal void StopAssembling()
    {
        if (!IsAssembling)
            return;
        Fail(null, 0);
        ShowAssembling(false);
    }

    internal bool Assemble(Player player)
    {
        if (FindArea() is not { } area || Station is not { } station ||
            TrackSpots.Find(Level, _target.Pick) is not { Edge: not null } spot)
            return false;
        var assembler = new TrainAssembler(Level, area, spot);
        Train train;
        try
        {
            train = assembler.Assemble(player.GetUUID());
        }
        catch (AssemblyException error)
        {
            Fail(error, assembler.Failing ?? 0);
            return false;
        }
        if (_lastName != null)
        {
            train.Name = _lastName;
            train.MapColor = _lastColor;
            _lastName = null;
            _lastColor = 0;
        }
        train.StayAt(station);
        station.ReserveFor(train);
        train.Sections.FindOccupied();
        train.Railway.Trains.Add(train);
        StopAssembling();
        return true;
    }

    internal void Rename(string name)
    {
        if (Station is not { } station || string.IsNullOrWhiteSpace(name))
            return;
        station.Name = name.Trim();
        Railway.Server.Announce(station);
        Publish();
    }

    internal void SetDoors(DoorControl doors)
    {
        Doors = doors;
        if (!Level.IsClientSide)
            Publish();
    }

    public override BlockEntity Clone()
    {
        var copy = new StationBlockEntity
        {
            Status = Status, Doors = Doors, Error = Error, FailedCarriage = FailedCarriage, _lastName = _lastName,
            _lastColor = _lastColor
        };
        Clone(copy);
        copy._target.CopyFrom(_target);
        return copy;
    }

    void IMovedBlockEntity.OnPlacedByContraption(StructureTransform transform) => _target.Turn(transform);

    public void FromClientTag(CompoundTag tag)
    {
        Read(tag);
        Status = new StationStatus(tag.GetLong(TrainTag), tag.GetBoolean(PresentTag), tag.GetBoolean(DisassemblyTag),
            tag.GetBoolean(BackwardsTag));
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        tag.PutLong(TrainTag, Status.Train);
        tag.PutBoolean(PresentTag, Status.IsPresent);
        tag.PutBoolean(DisassemblyTag, Status.CanDisassemble);
        tag.PutBoolean(BackwardsTag, Status.IsBackwards);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
        _lastName = tag.Contains(LastNameTag) ? tag.GetString(LastNameTag) : null;
        _lastColor = tag.GetInt(LastColorTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        if (_lastName != null)
        {
            tag.PutString(LastNameTag, _lastName);
            tag.PutInt(LastColorTag, _lastColor);
        }
        return base.Save(Write(tag));
    }

    private void Disassemble(Train train, AssemblyArea area)
    {
        if (!TrainDisassembler.Disassemble(train, area))
            return;
        _lastName = train.Name;
        _lastColor = train.MapColor;
    }

    private bool ShowAssembling(bool isAssembling)
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not StationBlock || Station is not { } station)
            return false;
        Level.SetBlock(Pos, StationBlock.SetAssembling(state, isAssembling), Block.UpdateAll, false);
        station.IsAssembling = isAssembling;
        Railway.Server.Announce(station);
        return true;
    }

    private void Fail(AssemblyException error, int carriage)
    {
        Error = error;
        FailedCarriage = carriage;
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
        AssemblyException.Save(tag, Error);
        tag.PutInt(FailedTag, FailedCarriage);
        tag.PutInt(DoorsTag, (int)Doors);
        _target.Save(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        Error = AssemblyException.Load(tag);
        FailedCarriage = tag.GetInt(FailedTag);
        Doors = DoorControls.FromIndex(tag.GetInt(DoorsTag));
        _target.Load(tag);
    }
}
