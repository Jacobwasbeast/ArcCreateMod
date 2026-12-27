using System;
using System.Collections.Generic;
using Arc.Api.BlockEntities;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Fans;
using ArcCreate.Fans.Treatments;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Depots;
using ArcCreate.Logistics.Filters;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Settings;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Logistics.Ejectors;

public sealed class EjectorBlockEntity : KineticBlockEntity, IDepot, INumbered
{
    private const string DistanceTag = "HorizontalDistance";
    private const string RiseTag = "VerticalDistance";
    private const string PowerTag = "Powered";
    private const string PhaseTag = "State";
    private const string LidTag = "Lid";
    private const int FullStack = 64;
    private const int FarThrow = 25;
    private const float FullSpeed = 256.0f;
    private const float SideSlotHeight = 6.0f;
    private const float SideSlotDepth = 15.5f;
    private const float TopSlotHeight = 10.5f;
    private const float TopSlotDepth = 13.0f;
    private const float QuarterTurn = 90.0f;
    private const double Inset = 1.0 / 16.0;
    private const double Nudge = 0.125;
    private const float LidVolume = 0.35f;
    private const float SpringVolume = 0.1f;
    private const float SpringPitch = 1.4f;
    private const float ClickVolume = 0.125f;
    private const float ClickPitch = 1.5f;
    private const float ClicksPerCharge = 5.0f;
    private const float SoundRange = 16.0f;

    private static readonly NumberRange s_stackSizes = new("create.weighted_ejector.stack_size", null, FullStack)
    {
        Lowest = 0, Word = new NumberWord(0, "*", "create.logistics.filter.any_amount_short")
    };

    private readonly EjectorItems _items;
    private readonly FlyingItems _flying;
    private readonly EjectorLid _lid = new();
    private readonly NumberSetting _stackSize = new(s_stackSizes, 0);
    private bool _isPowered;
    private bool _isPowerKnown;
    private bool _isTriggered;

    public EjectorBlockEntity()
    {
        _items = new EjectorItems(this);
        _flying = new FlyingItems(this);
    }

    DepotItems IDepot.Items => _items;

    NumberSetting INumbered.Number => _stackSize;

    bool INumbered.NeedsWrench => false;

    internal LaunchArc Arc { get; private set; } = new(1, 0);
    internal EjectorPhase Phase { get; private set; } = EjectorPhase.Retracting;
    internal int StackSize => _stackSize.Value;
    internal Direction Facing => HorizontalKineticBlock.FacingOf(GetState());
    internal BlockPos Target => Pos.Relative(Facing, Arc.Distance).Above(Arc.Rise);
    internal List<FlyingItem> Flying => _flying.All;
    internal double FlightTime => _flying.Duration;
    internal bool CanBeSteppedOn => Phase != EjectorPhase.Retracting && !_isPowered;

    private bool HasFunnel => BaseFunnelBlock.FindFacing(Level.GetBlockState(Pos.Above())) == Facing.GetOpposite();

    private float ChargeStep
    {
        get
        {
            float distance = MathF.Sqrt(Arc.Distance * Arc.Distance + Arc.Rise * Arc.Rise);
            return Math.Abs(Speed) / FullSpeed / distance;
        }
    }

    public bool CarriesFunnels => true;

    public override ulong GetType() => CreateLogistics.EjectorType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new EjectorBlockEntity();
        Clone(copy);
        return copy;
    }

    internal float GetOpening(float partialTicks) => _lid.Get(partialTicks);

    internal (double X, double Y, double Z) GetPoint(double time, Direction facing)
    {
        (double x, double y, double z) = Arc.GetPoint(time, facing);
        return (Pos.X + x, Pos.Y + y, Pos.Z + z);
    }

    public bool AcceptsFrom(Direction movement) => true;

    public bool CanReceive(Direction movement) => _items.CanReceive;

    public int CountRoom(ItemInstance stack, Direction movement) => _items.CountRoom(stack);

    public void Receive(BeltItem item, Direction movement) => _items.Receive(item, movement);

    bool IItemCarrier.HasCentred(float reach, Predicate<ItemInstance> accepts) => _items.HasCentred(reach, accepts);

    ItemInstance IItemCarrier.TakeCentred(Predicate<ItemInstance> accepts) => _items.TakeCentred(accepts);

    bool IAirTarget.Treat(AirTreatment treatment) => _items.Treat(treatment);

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        if (side == Direction.UP)
            return Phase == EjectorPhase.Charged
                ? null
                : new FilterSlot(Facing.GetOpposite(), TopSlotHeight, TopSlotDepth, QuarterTurn);
        return side.Axis == Facing.Axis ? new FilterSlot(side, SideSlotHeight, SideSlotDepth, 0.0f) : null;
    }

    void INumbered.OnNumberChanged()
    {
    }

    internal void CheckPower()
    {
        _isPowerKnown = true;
        bool isPowered = Level.HasNeighborSignal(Pos);
        if (isPowered == _isPowered)
            return;
        _isPowered = isPowered;
        Share();
    }

    internal void Aim(int distance, int rise, Direction facing)
    {
        Arc = LaunchArc.Limited(distance, rise);
        BlockState state = GetState();
        if (facing != Facing)
            Reorient(state.SetValue(HorizontalKineticBlock.FacingProperty, facing));
        Share();
    }

    internal void Trigger()
    {
        _isTriggered = true;
        if (Level.IsClientSide)
            return;
        foreach (Entity entity in FindEntities())
            if (entity is not Player && entity.IsAlive() && CanPush(entity))
                entity.SetPos(entity.X, entity.Y + Nudge, entity.Z);
    }

    internal void DropFlying(Direction facing) => _flying.DropAll(facing);

    internal void ShareFlight() => Share();

    protected override void TickClient()
    {
        _items.Tick();
        Advance();
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (!_isPowerKnown)
            CheckPower();
        _items.Tick();
        EjectorPhase before = Phase;
        Advance();
        _items.Flush();
        if (Phase != before)
            Share();
    }

    private void Advance()
    {
        if (_isTriggered)
        {
            _isTriggered = false;
            Launch();
        }

        _flying.Tick();
        switch (Phase)
        {
            case EjectorPhase.Launching:
                if (_lid.SwingOpen() && !Level.IsClientSide)
                    Phase = EjectorPhase.Retracting;
                break;
            case EjectorPhase.Charged:
                _lid.Close();
                if (!Level.IsClientSide && IsReady())
                    Trigger();
                break;
            default:
                Charge();
                break;
        }
    }

    private void Charge()
    {
        float step = ChargeStep;
        if (_lid.Lower(step) && !Level.IsClientSide)
            Phase = EjectorPhase.Charged;
        if (Level.IsClientSide || step == 0.0f)
            return;
        int interval = (int)(1.0f / (step * ClicksPerCharge)) + 1;
        if (Level.GetGameTime() % interval == 0)
            Play(SoundEvents.WoodButtonClickOff, ClickVolume, ClickPitch - _lid.Opening);
    }

    private bool IsReady()
    {
        if (_isPowered || !_items.IsReady)
            return false;
        ItemInstance held = _items.HeldStack;
        if (held.IsEmpty())
            return true;
        if (HasFunnel && (FindFunnel() is not { } funnel || funnel.CountRoom(held) < held.GetCount()))
            return false;
        return _flying.FindTarget() is not { } target ||
               target.CanReceive(Direction.Down) && target.CountRoom(held, Direction.Down) > 0;
    }

    private void Launch()
    {
        if (Level.IsClientSide)
        {
            if (Phase != EjectorPhase.Retracting)
                EjectorRide.Launch(this);
            return;
        }

        if (Phase != EjectorPhase.Charged)
            return;
        LaunchItems();
        LaunchEntities();
        Phase = EjectorPhase.Launching;
        Play(SoundEvents.WoodenTrapdoorClose, LidVolume, 1.0f);
        Play(SoundEvents.ChestOpen, SpringVolume, SpringPitch);
    }

    private void LaunchItems()
    {
        if (HasFunnel)
        {
            if (FindFunnel() is { } funnel)
                _items.PassTo(funnel);
            return;
        }

        Level.UpdateObservingBlocksAt(Pos, GetState().GetBlock());
        _items.Launch(_flying);
    }

    private void LaunchEntities()
    {
        foreach (Entity entity in FindEntities())
        {
            if (entity is Player player && Arc.Distance * Arc.Distance + Arc.Rise * Arc.Rise >= FarThrow * FarThrow)
                AndesiteAdvancements.FarthestEjector.AwardTo(player);
            if (entity is Player or ItemEntity || !entity.IsAlive() || !CanPush(entity))
                continue;
            entity.OnGround = false;
            entity.SetPos(Pos.X + 0.5, Pos.Y + 1.0, Pos.Z + 0.5);
            Arc.Launch(entity, Facing);
            entity.HurtMarked = true;
        }
    }

    private FunnelBlockEntity FindFunnel() => BeltFunnels.FindTaker(Level, Pos.Above(), Facing.GetOpposite());

    private List<Entity> FindEntities()
    {
        return Level.GetEntitiesOfClass(typeof(Entity),
            AABB.NewTemp(Pos.X + Inset, Pos.Y, Pos.Z + Inset, Pos.X + 1.0 - Inset, Pos.Y + 1.0, Pos.Z + 1.0 - Inset));
    }

    private static bool CanPush(Entity entity) => entity.GetPistonPushReaction() != (int)PistonPushReaction.Ignore;

    private void Play(SoundEvent sound, float volume, float pitch)
    {
        Level.PlaySound(null, Pos, sound, SoundSource.Blocks, volume, pitch, SoundRange);
    }

    private void Share()
    {
        MarkUnsaved();
        this.Sync();
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Read(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        Write(tag);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private void Read(CompoundTag tag)
    {
        if (tag.Contains(DistanceTag))
            Arc = LaunchArc.Limited(tag.GetInt(DistanceTag), tag.GetInt(RiseTag));
        _isPowered = tag.GetBoolean(PowerTag);
        if (tag.Contains(PhaseTag))
            Phase = (EjectorPhase)tag.GetByte(PhaseTag);
        if (tag.Contains(LidTag))
            _lid.Place(tag.GetFloat(LidTag));
        _stackSize.Load(tag);
        _items.Load(tag);
        _flying.Load(tag);
    }

    private void Write(CompoundTag tag)
    {
        tag.PutInt(DistanceTag, Arc.Distance);
        tag.PutInt(RiseTag, Arc.Rise);
        tag.PutBoolean(PowerTag, _isPowered);
        tag.PutByte(PhaseTag, (byte)Phase);
        tag.PutFloat(LidTag, _lid.Opening);
        _stackSize.Save(tag);
        _items.Save(tag);
        _flying.Save(tag);
    }
}
