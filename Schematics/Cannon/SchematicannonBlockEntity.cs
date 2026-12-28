using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Belts;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Stations;
using ArcCreate.Schematics.Templates;
using ArcCreate.Settings.Server;
using ArcCreate.Worlds;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Schematics.Cannon;

public sealed class SchematicannonBlockEntity : StationBlockEntity, ITickable, IPrintRule
{
    internal const int SchematicSlot = 0;
    internal const int OutputSlot = 1;
    internal const int PaperSlot = 2;
    internal const int ListSlot = 3;
    internal const int FuelSlot = 4;
    private const int Slots = 5;
    private const int RetryTicks = 10;
    private const int PaperTicks = 20;
    private const double LongestRange = 256.0;
    private const double Clearance = 2.0;
    private const double ViewDistance = 128.0;
    private const float LaunchVolume = 0.1f;
    private const float LaunchPitch = 1.1f;
    private const float FinishPitch = 0.7f;
    private const float SoundRange = 16.0f;
    private const string OptionsTag = "Options";
    private const string StateTag = "State";
    private const string StatusTag = "Status";
    private const string WaitingTag = "Waiting";
    private const string PlacedTag = "Placed";
    private const string TotalTag = "Total";
    private const string ShotsTag = "Shots";
    private const string CrateTag = "Crate";
    private const string MissingTag = "Missing";
    private const string TargetTag = "Target";
    private const string YawTag = "Yaw";
    private const string FlightsTag = "Flights";
    private const string NextFlightTag = "NextFlight";
    private const string ProgressTag = "Progress";

    private readonly CannonSupply _supply = new();
    private readonly List<Flight> _flights = new();
    private CannonJob _job;
    private CompoundTag _savedProgress;
    private BlockPos? _target;
    private float _restingYaw;
    private int _nextFlight;
    private int _cooldown;
    private int _paperTicks;
    private bool _isWaiting;
    private bool _needsSync;

    public SchematicannonBlockEntity() : base(Slots)
    {
    }

    internal CannonOptions Options { get; private set; } = CannonOptions.Default;
    internal CannonState State { get; private set; }
    internal string Status { get; private set; } = CannonStatus.Idle;
    internal ItemInstance Missing { get; private set; } = ItemInstance.Empty;
    internal int Placed { get; private set; }
    internal int Total { get; private set; }
    internal int Shots { get; private set; }
    internal bool HasCrate { get; private set; }
    internal IReadOnlyList<Flight> Flights => _flights;
    internal CannonAim Aim { get; } = new();
    internal float Progress => Total == 0 ? 0.0f : Math.Min(1.0f, (float)Placed / Total);
    internal override string TitleKey => "create.gui.schematicannon.title";

    public override ulong GetType() => CreateSchematics.CannonType.GetGameType();

    public override double GetViewDistance() => ViewDistance * ViewDistance;

    internal override AbstractContainerMenu MakeMenu(Inventory inventory) => new SchematicannonMenu(inventory, this);

    internal override bool CanPlaceItem(int slot, ItemInstance item)
    {
        return slot switch
        {
            SchematicSlot => item.GetItem() is SchematicItem,
            PaperSlot => ChecklistPapers.Has(item.GetItem()),
            FuelSlot => item.GetItem() == ConsolesForever.Items.Items.Gunpowder,
            _ => false
        };
    }

    internal void SetUp(ItemInstance item, float yaw)
    {
        _restingYaw = yaw;
        if (item?.Tag != null && item.Tag.Contains(OptionsTag))
            Options = CannonOptions.Load(item.Tag.GetCompound(OptionsTag));
        SetChanged();
        this.Sync();
    }

    internal ItemInstance MakeItem()
    {
        var item = new ItemInstance(CreateSchematics.Cannon);
        if (Options == CannonOptions.Default)
            return item;
        var tag = new CompoundTag();
        tag.Put(OptionsTag, Options.Save());
        item.SetTag(tag);
        return item;
    }

    internal bool Press(CannonButton button)
    {
        switch (button)
        {
            case CannonButton.Start when _job is { IsStarted: true } && State != CannonState.Running:
                _cooldown = 0;
                Show(CannonState.Running, CannonStatus.Running);
                break;
            case CannonButton.Pause when State == CannonState.Running || _isWaiting:
                Show(CannonState.Paused, CannonStatus.Paused);
                break;
            case CannonButton.Stop when _job is { IsStarted: true }:
                EndJob();
                Show(CannonState.Stopped, CannonStatus.Stopped);
                break;
            case CannonButton.Mode:
                Options = Options.WithNextMode();
                break;
            case CannonButton.SkipMissing:
                Options = Options with { SkipsMissing = !Options.SkipsMissing };
                break;
            case CannonButton.KeepBlockEntities:
                Options = Options with { ReplacesBlockEntities = !Options.ReplacesBlockEntities };
                break;
            default:
                return false;
        }

        _needsSync = true;
        SetChanged();
        return true;
    }

    public override void Tick()
    {
        TickFlights();
        if (Level.IsClientSide)
        {
            Aim.Tick(Pos, _target, _restingYaw);
            return;
        }

        if (Shots == 0 && !Items.RemoveItem(FuelSlot, 1).IsEmpty())
            Refuel();
        UpdateJob();
        if (_job is { IsStarted: true })
        {
            TickPaper();
            if (_job.AdvanceCount(_supply))
            {
                Total = Placed + _job.PartsLeft;
                _needsSync = true;
            }

            if (State == CannonState.Running || _isWaiting)
                Print();
        }

        if (!_needsSync)
            return;
        _needsSync = false;
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    bool IPrintRule.Allows(BlockPos pos, BlockState state, BlockState replaced, BlockState replacedPartner)
    {
        if (pos.DistSqr(Pos) < Clearance * Clearance || state.GetBlock() == Blocks.StructureVoid ||
            SchematicPlacer.IsSecondHalf(state) ||
            BeltBlock.IsBelt(state) && BeltBlock.PartOf(state) == BeltPart.Middle)
            return false;
        if (!Options.ReplacesBlockEntities && (replaced.GetBlock() is IEntityBlock ||
                                               replacedPartner?.GetBlock() is IEntityBlock))
            return false;
        if (state.GetBlock() == Blocks.Air)
            return Options.Mode == ReplaceMode.SolidByEmpty;
        return Options.Mode switch
        {
            ReplaceMode.KeepSolid => !IsSolid(replaced) && !IsSolid(replacedPartner),
            ReplaceMode.SolidBySolid => IsSolid(state) || !IsSolid(replaced) && !IsSolid(replacedPartner),
            _ => true
        };
    }

    private static bool IsSolid(BlockState state) => state != null && state.IsSolidBlockingCubeAndNotSignalSource();

    private void TickFlights()
    {
        for (int i = 0; i < _flights.Count; i++)
        {
            Flight flight = _flights[i];
            if (Level.IsClientSide && flight.TicksLeft == flight.TotalTicks)
                CannonSmoke.Puff(Level, Pos, flight.Target);
            if (!flight.Advance())
                continue;
            _flights.RemoveAt(i--);
            if (Level.IsClientSide)
                continue;
            flight.Land(Level);
            Level.BlockEntityChanged(Pos, this);
        }
    }

    private void UpdateJob()
    {
        if (_job is { IsStarted: true } && Items.GetItem(SchematicSlot) is var held && !held.IsEmpty() &&
            Blueprint.Read(held) == _job.Blueprint)
            return;
        if (Items.GetItem(SchematicSlot).IsEmpty())
        {
            bool isResult = Status is CannonStatus.Finished or CannonStatus.Expired;
            if (_job == null && (Status == CannonStatus.Idle ||
                                 isResult && !Items.GetItem(OutputSlot).IsEmpty()))
                return;
            EndJob();
            Show(CannonState.Stopped, CannonStatus.Idle);
            return;
        }

        Blueprint? blueprint = Blueprint.Read(Items.GetItem(SchematicSlot));
        if (FindProblem(blueprint) is { } problem)
        {
            EndJob();
            Show(CannonState.Stopped, problem);
            return;
        }

        if (_job == null || _job.Blueprint != blueprint.Value)
        {
            CompoundTag progress = _savedProgress;
            if (progress == null)
                EndJob();
            _job = new CannonJob(Level, blueprint.Value, this);
        }

        SchematicLoad load = ServerSchematics.Find(blueprint.Value.Key);
        if (!load.IsDone)
            return;
        if (load.Template == null)
        {
            EndJob();
            if (ReturnSchematic())
                Show(CannonState.Stopped, CannonStatus.Expired);
            return;
        }

        _job.Start(load.Template, _savedProgress);
        if (_savedProgress == null)
        {
            _job.Count();
            Show(CannonState.Paused, CannonStatus.Ready);
        }

        _supply.Find(Level, Pos);
        HasCrate = _supply.HasCrate;
        _savedProgress = null;
    }

    private string FindProblem(Blueprint? blueprint)
    {
        if (blueprint is not { } given)
            return CannonStatus.Invalid;
        if (!given.IsDeployed)
            return CannonStatus.NotPlaced;
        return given.Placement.Anchor.DistSqr(Pos) > LongestRange * LongestRange ? CannonStatus.OutsideRange : null;
    }

    private void Print()
    {
        if (_cooldown > 0)
        {
            _cooldown--;
            return;
        }

        _supply.Find(Level, Pos);
        if (HasCrate != _supply.HasCrate)
        {
            HasCrate = _supply.HasCrate;
            _needsSync = true;
        }

        if (!HasCrate && Shots == 0)
        {
            if (!_supply.TakeGunpowder())
            {
                Wait(CannonStatus.NoFuel, ItemInstance.Empty);
                return;
            }

            Refuel();
        }

        switch (_job.Advance(_supply, Options.SkipsMissing, Options.Mode == ReplaceMode.SolidByEmpty))
        {
            case CannonStep.Shot:
                Launch(_job.Part, _job.Icon);
                break;
            case CannonStep.Missing:
                Wait(CannonStatus.Missing, _job.Icon);
                break;
            case CannonStep.NotLoaded:
                Wait(CannonStatus.NotLoaded, ItemInstance.Empty);
                break;
            case CannonStep.Finished:
                Finish();
                break;
            case CannonStep.Skipping:
                Show(CannonState.Running, CannonStatus.Skipping);
                break;
            default:
                Show(CannonState.Running, CannonStatus.Searching);
                break;
        }
    }

    private void Launch(PrintedPart part, ItemInstance icon)
    {
        bool isClearing = part.Shown?.GetBlock() == Blocks.Air;
        _flights.Add(new Flight(_nextFlight++, Pos, part, icon));
        _target = part.Target;
        _cooldown = SchematicSettings.ShotDelay.Value;
        if (!isClearing)
            Placed++;
        if (!HasCrate)
            Shots--;
        Show(CannonState.Running, isClearing ? CannonStatus.Clearing : CannonStatus.Placing);
        _needsSync = true;
        Level.PlaySound(null, Pos, SoundEvents.GenericExplode, SoundSource.Blocks, LaunchVolume, LaunchPitch,
            SoundRange);
    }

    private void Finish()
    {
        if (!ReturnSchematic())
        {
            _cooldown = RetryTicks;
            return;
        }

        EndJob();
        Show(CannonState.Stopped, CannonStatus.Finished);
        Level.PlaySound(null, Pos, SoundEvents.NoteBell, SoundSource.Blocks, 1.0f, FinishPitch, SoundRange);
    }

    private bool ReturnSchematic()
    {
        ItemInstance empties = Items.GetItem(OutputSlot);
        if (!empties.IsEmpty() && empties.GetCount() >= empties.GetMaxStackSize())
            return false;
        Items.RemoveItem(SchematicSlot, 1);
        Items.SetItem(OutputSlot, new ItemInstance(CreateSchematics.Empty, empties.GetCount() + 1));
        return true;
    }

    private void TickPaper()
    {
        if (Items.GetItem(PaperSlot).IsEmpty() || !Items.GetItem(ListSlot).IsEmpty())
        {
            _paperTicks = 0;
            return;
        }

        if (_paperTicks == 0)
        {
            _supply.Find(Level, Pos);
            _job.Count();
        }

        if (_paperTicks < PaperTicks)
        {
            _paperTicks++;
            return;
        }

        if (_job.IsCounting)
            return;
        ItemInstance paper = Items.RemoveItem(PaperSlot, 1);
        Items.SetItem(ListSlot, ChecklistPapers.Write(paper.GetItem(), _job.Materials));
        _paperTicks = 0;
    }

    private void Refuel()
    {
        Shots = SchematicSettings.ShotsPerGunpowder.Value;
        _needsSync = true;
    }

    private void Wait(string status, ItemInstance missing)
    {
        _cooldown = RetryTicks;
        Show(CannonState.Paused, status);
        _isWaiting = true;
        if (ItemInstance.Matches(Missing, missing, true))
            return;
        Missing = missing;
        _needsSync = true;
    }

    private void Show(CannonState state, string status)
    {
        _needsSync |= State != state || Status != status || !Missing.IsEmpty() && status != CannonStatus.Missing;
        State = state;
        Status = status;
        _isWaiting = false;
        if (status != CannonStatus.Missing)
            Missing = ItemInstance.Empty;
    }

    private void EndJob()
    {
        _needsSync |= _job != null || _savedProgress != null || _target != null || Placed != 0 || Total != 0;
        _job = null;
        _savedProgress = null;
        _target = null;
        _cooldown = 0;
        _paperTicks = 0;
        Placed = 0;
        Total = 0;
    }

    public override BlockEntity Clone()
    {
        var copy = new SchematicannonBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        ReadShown(tag);
        _isWaiting = tag.GetBoolean(WaitingTag);
        _nextFlight = tag.GetInt(NextFlightTag);
        _savedProgress = tag.Contains(ProgressTag) ? tag.GetCompound(ProgressTag) : null;
        _job = null;
        _flights.Clear();
        ListTag flights = tag.GetList(FlightsTag, Tag.TagCompound);
        for (int i = 0; i < flights.Size(); i++)
            _flights.Add(new Flight(flights.GetCompound(i)));
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        WriteShown(tag, true);
        tag.PutBoolean(WaitingTag, _isWaiting);
        tag.PutInt(NextFlightTag, _nextFlight);
        if (_job is { IsStarted: true })
            tag.Put(ProgressTag, _job.Save());
        else if (_savedProgress != null)
            tag.Put(ProgressTag, _savedProgress.Copy());
        return tag;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        ReadShown(tag);
        ListTag flights = tag.GetList(FlightsTag, Tag.TagCompound);
        for (int i = 0; i < flights.Size(); i++)
        {
            var flight = new Flight(flights.GetCompound(i));
            if (flight.Id < _nextFlight)
                continue;
            _flights.Add(flight);
            _nextFlight = flight.Id + 1;
        }
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        WriteShown(tag, false);
        return ClientTag.Fit(tag);
    }

    private void ReadShown(CompoundTag tag)
    {
        Options = CannonOptions.Load(tag.GetCompound(OptionsTag));
        State = (CannonState)tag.GetByte(StateTag);
        Status = tag.Contains(StatusTag) ? tag.GetString(StatusTag) : CannonStatus.Idle;
        Placed = tag.GetInt(PlacedTag);
        Total = tag.GetInt(TotalTag);
        Shots = tag.GetInt(ShotsTag);
        HasCrate = tag.GetBoolean(CrateTag);
        _restingYaw = tag.GetFloat(YawTag);
        Missing = tag.Contains(MissingTag) ? new ItemInstance(tag.GetCompound(MissingTag)) : ItemInstance.Empty;
        _target = tag.Contains(TargetTag) ? BlockPos.DecompressBlockPos(tag.GetLong(TargetTag)) : null;
    }

    private void WriteShown(CompoundTag tag, bool isWhole)
    {
        tag.Put(OptionsTag, Options.Save());
        tag.PutByte(StateTag, (byte)State);
        tag.PutString(StatusTag, Status);
        tag.PutInt(PlacedTag, Placed);
        tag.PutInt(TotalTag, Total);
        tag.PutInt(ShotsTag, Shots);
        tag.PutBoolean(CrateTag, HasCrate);
        tag.PutFloat(YawTag, _restingYaw);
        if (!Missing.IsEmpty())
            tag.Put(MissingTag, Missing.Save(new CompoundTag()));
        if (_target is { } target)
            tag.PutLong(TargetTag, target.CompressBlockPos());
        var flights = new ListTag();
        foreach (Flight flight in _flights)
            flights.Add(flight.Save(isWhole));
        tag.Put(FlightsTag, flights);
    }
}
