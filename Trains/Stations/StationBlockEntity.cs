using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Contraptions;
using ArcCreate.Decoration.Doors;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ArcCreate.Logistics.Depots;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Schedules;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Trains.Stations;

public sealed class StationBlockEntity : BlockEntity, ITickable, IBlockEntityClientSerializable, ITrackTargeting,
    IMovedBlockEntity, IDepot
{
    private const string TrainTag = "ImminentTrain";
    private const string PresentTag = "TrainPresent";
    private const string DisassemblyTag = "TrainCanDisassemble";
    private const string BackwardsTag = "TrainBackwards";
    private const string FailedTag = "FailedCarriageIndex";
    private const string ScheduledTag = "TrainHasSchedule";
    private const string AutomaticTag = "TrainHasAutoSchedule";
    private const string DoorsTag = "DoorControl";
    private const string LastNameTag = "PrevTrainName";
    private const string LastColorTag = "PrevTrainColor";
    private const double ViewDistance = 192.0;
    private const float SoundRange = 16.0f;
    private const int Sparkles = 8;
    private const double SparkleSpread = 0.35;
    private const double SparkleRise = 0.05;
    private const int BeamSparks = 10;
    private const double BeamRise = 0.25;
    private const double BeamSpeed = 0.005;

    private readonly TrackTarget _target;
    private readonly ScheduleShelf _shelf;
    private string _lastName;
    private int _lastColor;

    public StationBlockEntity()
    {
        _target = new TrackTarget(this, EdgePointKind.Station, Publish);
        _shelf = new ScheduleShelf(this);
    }

    BlockPos ITrackTargeting.Pos => Pos;
    Level ITrackTargeting.Level => Level;
    TrackTarget ITrackTargeting.Target => _target;
    DepotItems IDepot.Items => _shelf;
    public bool CarriesFunnels => true;

    internal TrackTarget Target => _target;
    internal StationPoint Station => _target.Point as StationPoint;
    internal StationStatus Status { get; private set; }
    internal DoorControl Doors { get; private set; }
    internal AssemblyException Error { get; private set; }
    internal int FailedCarriage { get; private set; }
    internal StationFlag Flag { get; } =
        new(ContraptionSounds.ShowDisassembled, ContraptionSounds.ShowAssembled);
    internal bool IsAssembling => StationBlock.IsAssembling(Level.GetBlockState(Pos));

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    public override ulong GetType() => CreateStations.StationType.GetGameType();

    public bool AcceptsFrom(Direction movement) => true;

    public bool CanReceive(Direction movement) => _shelf.CanReceive;

    public int CountRoom(ItemInstance stack, Direction movement) => _shelf.CountRoom(stack);

    public void Receive(BeltItem item, Direction movement) => _shelf.Receive(item, movement);

    bool IItemCarrier.HasCentred(float reach, Predicate<ItemInstance> accepts) => _shelf.HasCentred(reach, accepts);

    ItemInstance IItemCarrier.TakeCentred(Predicate<ItemInstance> accepts) => _shelf.TakeCentred(accepts);

    bool IAirTarget.Treat(AirTreatment treatment) => _shelf.Treat(treatment);

    public override void Tick()
    {
        _shelf.Tick();
        if (Level.IsClientSide)
        {
            Flag.Tick(Level, Pos, Status.IsPresent || IsAssembling);
            return;
        }
        _target.Tick();
        bool isShelfChanged = _shelf.Flush();
        if (Station is not { } station)
            return;
        Train train = station.ImminentTrain;
        bool isPresent = train != null && train.Station == station;
        var status = new StationStatus(train?.Id ?? 0L, isPresent, isPresent && train.CanDisassemble,
            train is { IsBackwards: true }, train is { IsScheduled: true }, train is { Runner.IsAutomatic: true });
        bool arrives = isPresent && !Status.IsPresent;
        bool isPresenceNew = isPresent != Status.IsPresent;
        if (status != Status)
        {
            Status = status;
            Publish();
        }

        if (isPresenceNew)
            DisplayLinkBlock.Notify(Level, Pos);
        if (isPresent && (arrives || isShelfChanged))
            HandOver(train);
    }

    internal void ReturnSchedule(Train train, Player player)
    {
        ItemInstance schedule = train.Runner.GiveBack();
        if (schedule.IsEmpty())
            return;
        if (player != null && player.GetMainHandItem().IsEmpty())
            player.Inventory.PlaceItemBackInInventory(Level, schedule);
        else
            Block.PopResource(Level, Pos, schedule);
    }

    internal static void ShowTrain(CompoundTag tag, bool isPresent) => tag.PutBoolean(PresentTag, isPresent);

    internal AssemblyArea FindArea() => AssemblyArea.Find(_target, Level);

    internal bool StartAssembling(Player player)
    {
        if (IsAssembling || Station is not { } station || FindArea() is not { } area)
            return false;
        if (station.PresentTrain is { } train)
            Disassemble(train, area, player);
        if (!ShowAssembling(true))
            return true;
        foreach (Train other in new List<Train>(Railway.Server.Trains.All))
            if (other.Navigation.Destination == station)
                other.Navigation.Start(other.Runner.StartStep() ??
                                       other.Navigation.FindRoute(new[] { station }, null));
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
        TrainAwards.GiveBuilt(train, this);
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

    public void FromClientTag(CompoundTag tag) => Read(tag);

    public CompoundTag ToClientTag(CompoundTag tag) => Write(tag);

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

    private void HandOver(Train train)
    {
        if (ScheduleItem.Read(_shelf.HeldStack) is not { Steps.Count: > 0 } schedule)
            return;
        ReturnSchedule(train, null);
        train.Runner.Follow(schedule, true);
        TrainAdvancements.Conductor.AwardTo(this);
        Level.PlaySound(null, Pos, SoundEvents.NoteBell, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        if (Level is not ServerLevel level)
            return;
        double x = Pos.X + 0.5;
        double y = Pos.Y + 1.0;
        double z = Pos.Z + 0.5;
        level.SendParticles(ParticleType.ParticleHappyVillager, x, y, z, Sparkles, SparkleSpread, SparkleRise,
            SparkleSpread, 1.0, Array.Empty<int>());
        level.SendParticles(ParticleType.ParticleEndRod, x, y + BeamRise, z, BeamSparks, SparkleRise, 1.0,
            SparkleRise, BeamSpeed, Array.Empty<int>());
    }

    private void Disassemble(Train train, AssemblyArea area, Player player)
    {
        if (!TrainDisassembler.Disassemble(train, area))
            return;
        ReturnSchedule(train, player);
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
        _shelf.Save(tag);
        tag.PutLong(TrainTag, Status.Train);
        tag.PutBoolean(PresentTag, Status.IsPresent);
        tag.PutBoolean(DisassemblyTag, Status.CanDisassemble);
        tag.PutBoolean(BackwardsTag, Status.IsBackwards);
        tag.PutBoolean(ScheduledTag, Status.IsScheduled);
        tag.PutBoolean(AutomaticTag, Status.IsAutomatic);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        Error = AssemblyException.Load(tag);
        FailedCarriage = tag.GetInt(FailedTag);
        Doors = DoorControls.FromIndex(tag.GetInt(DoorsTag));
        _target.Load(tag);
        _shelf.Load(tag);
        Status = new StationStatus(tag.GetLong(TrainTag), tag.GetBoolean(PresentTag), tag.GetBoolean(DisassemblyTag),
            tag.GetBoolean(BackwardsTag), tag.GetBoolean(ScheduledTag), tag.GetBoolean(AutomaticTag));
    }
}
