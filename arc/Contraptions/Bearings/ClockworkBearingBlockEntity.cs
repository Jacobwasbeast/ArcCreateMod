using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ArcCreate.Timekeeping;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Bearings;

public sealed class ClockworkBearingBlockEntity : KineticBlockEntity, IAssembler, IBearing,
    IContraptionController, INumbered, IPosed
{
    private const int IconRow = 5;
    private const string RunningTag = "Running";
    private const string HourTag = "HourAngle";
    private const string MinuteTag = "MinuteAngle";
    private const float DegreesPerTick = 0.3f;
    private const float FullTurn = 360.0f;
    private const int SyncInterval = 3;

    private static readonly NumberRange s_orders = new("create.contraptions.clockwork.clock_hands",
        new NumberOption("create.contraptions.clockwork.hour_first", 0, IconRow),
        new NumberOption("create.contraptions.clockwork.minute_first", 1, IconRow),
        new NumberOption("create.contraptions.clockwork.hour_first_24", 2, IconRow));

    private readonly NumberSetting _order = new(s_orders, 0);
    private readonly BearingHand _hour = new(HourTag);
    private readonly BearingHand _minute = new(MinuteTag);
    private bool _followsRotation;
    private int _untilSync;

    NumberSetting INumbered.Number => _order;

    bool INumbered.NeedsWrench => false;

    float IPosed.Pose
    {
        get => _hour.Angle;
        set => _hour.Angle = value;
    }

    internal AssemblyException Error { get; private set; }
    AssemblyException IAssembler.Error => Error;

    public bool IsRunning { get; private set; }

    private HandOrder Order => (HandOrder)_order.Value;
    private Direction Facing => FacingKineticBlock.FacingOf(GetState());
    private float FastestMinute => System.Math.Abs(Speed) * DegreesPerTick;
    private float FastestHour => FastestMinute / 2.0f;
    private float HourTarget => Order == HandOrder.MinuteFirst
        ? GetMinuteAngle()
        : GetHourAngle(Order == HandOrder.FullDayHourFirst ? DayClock.HoursPerDay : DayClock.HoursPerTurn);
    private float MinuteTarget =>
        Order == HandOrder.MinuteFirst ? GetHourAngle(DayClock.HoursPerTurn) : GetMinuteAngle();

    public override ulong GetType() => CreateContraptions.ClockworkBearingType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ClockworkBearingBlockEntity();
        Clone(copy);
        copy._order.Set(_order.Value);
        return copy;
    }

    public void Toggle()
    {
        if (IsRunning)
            Disassemble();
        else
            _followsRotation = true;
    }

    public void Disassemble()
    {
        if (!IsRunning && _hour.Moved == null && _minute.Moved == null)
            return;
        _hour.Disassemble();
        _minute.Disassemble();
        IsRunning = false;
        RequestSync();
    }

    public float GetAngle(float partialTicks) => _hour.GetAngle(HourTarget, FastestHour, partialTicks);

    FilterSlot? INumbered.FindNumberSlot(Direction side) => FacingSlots.Find(side, Facing);

    void INumbered.OnNumberChanged()
    {
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (IsRemoved())
            return;
        if (_followsRotation)
        {
            _followsRotation = false;
            if (!IsRunning)
                Assemble();
            else if (Speed == 0.0f)
                Disassemble();
            return;
        }

        if (_hour.Moved != null && ++_untilSync >= SyncInterval)
        {
            _untilSync = 0;
            RequestSync();
        }

        TurnHands();
    }

    protected override void TickClient()
    {
        _hour.Settle();
        _minute.Settle();
        TurnHands();
    }

    protected override void OnSpeedChanged(float before)
    {
        base.OnSpeedChanged(before);
        _followsRotation = true;
    }

    private void TurnHands()
    {
        if (!IsRunning)
            return;
        _hour.Turn(HourTarget, FastestHour);
        _minute.Turn(MinuteTarget, FastestMinute);
    }

    private float GetHourAngle(int hoursPerTurn)
    {
        return GetTurned(DayClock.Read(Level).Hours % hoursPerTurn, hoursPerTurn);
    }

    private float GetMinuteAngle() => GetTurned(DayClock.Read(Level).Minutes, DayClock.MinutesPerHour);

    private float GetTurned(int part, int parts)
    {
        float turned = FullTurn / parts * part;
        return AxisMath.IsPositive(Facing) ? -turned : turned;
    }

    private void Assemble()
    {
        ClockworkContraption hour;
        ClockworkContraption minute;
        try
        {
            (hour, minute) = ClockworkContraption.Assemble(Level, Pos, Facing);
        }
        catch (AssemblyException error)
        {
            Error = error;
            RequestSync();
            return;
        }

        Error = null;
        if (hour == null)
            return;
        _hour.Assemble(Level, Pos, hour);
        if (minute != null)
            _minute.Assemble(Level, Pos, minute);
        BrassAdvancements.ClockworkBearing.AwardTo(this);
        if (hour.BreaksBlocks || minute is { BreaksBlocks: true })
            AndesiteAdvancements.ContraptionActors.AwardTo(this);
        IsRunning = true;
        RequestSync();
    }

    bool IContraptionController.IsAttachedTo(ControlledContraptionEntity entity)
    {
        return _hour.Moved == entity || _minute.Moved == entity;
    }

    void IContraptionController.Attach(ControlledContraptionEntity entity)
    {
        if (entity.Contraption is not ClockworkContraption contraption ||
            GetState().GetBlock() is not ClockworkBearingBlock)
            return;
        (contraption.IsMinuteHand ? _minute : _hour).Attach(entity, contraption);
        if (Level.IsClientSide)
            return;
        IsRunning = true;
        MarkUnsaved();
        RequestSync();
    }

    void IContraptionController.OnStalled() => RequestSync();

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadState(tag);
        _hour.Load(tag);
        _minute.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveState(tag);
        return tag;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadState(tag);
        _hour.Follow(tag, IsRunning);
        _minute.Follow(tag, IsRunning);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        base.ToClientTag(tag);
        SaveState(tag);
        return tag;
    }

    private void LoadState(CompoundTag tag)
    {
        IsRunning = tag.GetBoolean(RunningTag);
        Error = AssemblyException.Load(tag);
        _order.Load(tag);
    }

    private void SaveState(CompoundTag tag)
    {
        tag.PutBoolean(RunningTag, IsRunning);
        AssemblyException.Save(tag, Error);
        _order.Save(tag);
        _hour.Save(tag);
        _minute.Save(tag);
    }
}
