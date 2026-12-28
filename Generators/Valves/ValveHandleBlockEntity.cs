using System;
using Arc.Api.BlockEntities;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Relays;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Generators.Valves;

public sealed class ValveHandleBlockEntity : GeneratorBlockEntity, INumbered
{
    private const string TurningTag = "InUse";
    private const string BackwardsTag = "Backwards";
    private const string TotalTag = "TotalUseTicks";
    private const string TargetTag = "TargetAngle";
    private const float TurnSpeed = 32.0f;
    private const float DegreesPerTick = 0.3f;
    private const int StartAngle = 45;
    private const int HighestAngle = 180;
    private const int LargeAngle = 135;
    private const int SmallTurn = 90;
    private const int LargeTurn = 180;
    private const int ExtraTicks = 2;
    private const int Cooldown = 4;
    private const float SlotDepth = 4.5f;

    private static readonly NumberRange s_range = new("create.kinetics.valve_handle.rotated_angle",
        "create.generic.unit.degrees", HighestAngle) { Sides = TurnDirections.Sides };

    private readonly NumberSetting _angle = new(s_range, StartAngle);
    private int _turning;
    private int _total;
    private int _target;
    private int _cooldown;
    private bool _backwards;

    NumberSetting INumbered.Number => _angle;

    bool INumbered.NeedsWrench => true;

    internal bool TurnsWithNetwork => _turning == 0 && Source.HasValue && Speed != 0.0f;

    protected override bool SetsTurnGoal => true;

    protected override float GeneratedSpeed
    {
        get
        {
            if (_turning == 0 || GetState().GetBlock() is not ValveHandleBlock)
                return 0.0f;
            bool isClockwise = _angle.Value < 0 != _backwards;
            return AxisMath.IsPositive(FacingKineticBlock.FacingOf(GetState())) != isClockwise ? TurnSpeed : -TurnSpeed;
        }
    }

    public override ulong GetType() => CreateRotation.ValveHandleType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ValveHandleBlockEntity();
        Clone(copy);
        copy._angle.Set(_angle.Value);
        copy._target = _target;
        copy._backwards = _backwards;
        return copy;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        if (_turning != 0 || side != FacingKineticBlock.FacingOf(GetState()))
            return null;
        return FilterSlot.Centred(side, SlotDepth, side.Axis == DirectionAxis.Y ? Direction.South : Direction.Down);
    }

    void INumbered.OnNumberChanged()
    {
    }

    internal void Turn(bool backwards)
    {
        if (TheoreticalSpeed != 0.0f || _turning > 0 || _cooldown > 0)
            return;
        int angle = Math.Abs(_angle.Value);
        _turning = (int)Math.Ceiling(angle / (TurnSpeed * DegreesPerTick)) + ExtraTicks;
        _total = _turning;
        _target = Math.Sign(_angle.Value) * (angle > LargeAngle ? LargeTurn : SmallTurn);
        _backwards = backwards;
        _cooldown = Cooldown;
        TurnGoal = TurnTarget.At(TurnUnit.Degrees, angle, TurnSpeed);
        UpdateGeneratedSpeed();
        this.Sync();
    }

    internal void CopyFrom(ValveHandleBlockEntity other)
    {
        _angle.Set(other._angle.Value);
        _target = other._target;
        _backwards = other._backwards;
        MarkUnsaved();
        this.Sync();
    }

    internal float GetAngle(float partialTicks)
    {
        float turned = _turning > 0 && _total > 0
            ? _target * Math.Min(_total, _total - _turning + partialTicks) / _total
            : _target;
        return AxisMath.IsPositive(FacingKineticBlock.FacingOf(GetState())) != _backwards ? turned : -turned;
    }

    protected override void TickClient()
    {
        base.TickClient();
        if (_turning > 0)
            _turning--;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (_turning == 0 && _cooldown > 0)
            _cooldown--;
        if (_turning > 0 && --_turning == 0)
            UpdateGeneratedSpeed();
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        LoadTurn(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        SaveTurn(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadTurn(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveTurn(tag);
        return tag;
    }

    private void LoadTurn(CompoundTag tag)
    {
        _angle.Load(tag);
        _turning = tag.GetInt(TurningTag);
        _backwards = tag.GetBoolean(BackwardsTag);
        _total = tag.GetInt(TotalTag);
        _target = tag.GetInt(TargetTag);
    }

    private void SaveTurn(CompoundTag tag)
    {
        _angle.Save(tag);
        tag.PutInt(TurningTag, _turning);
        tag.PutBoolean(BackwardsTag, _backwards);
        tag.PutInt(TotalTag, _total);
        tag.PutInt(TargetTag, _target);
    }
}
