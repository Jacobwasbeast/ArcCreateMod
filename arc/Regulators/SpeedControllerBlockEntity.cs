using System;
using ArcCreate.Advancements;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Relays;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Regulators;

public sealed class SpeedControllerBlockEntity : KineticBlockEntity, INumbered
{
    private const int StartSpeed = 16;
    private const float SlotHeight = 11.0f;
    private const float SlotDepth = 15.5f;

    private static readonly NumberRange s_range = new("create.kinetics.speed_controller.rotation_speed",
        "create.generic.unit.rpm", KineticSettings.FastestSpeed)
    {
        Sides = TurnDirections.Sides, CopyKey = CopyKeys.Speed
    };

    private readonly NumberSetting _target = new(s_range, StartSpeed);

    NumberSetting INumbered.Number => _target;

    bool INumbered.NeedsWrench => false;

    internal bool HasBracket
    {
        get
        {
            BlockState above = Level.GetBlockState(Pos.Above());
            return above.GetBlock() is CogwheelBlock && SpeedControllerBlock.FindCogAxis(Level, Pos) != null;
        }
    }

    public override ulong GetType() => CreateRotation.SpeedControllerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SpeedControllerBlockEntity();
        Clone(copy);
        copy._target.Set(_target.Value);
        return copy;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        if (side.Axis == DirectionAxis.Y || GetState().GetBlock() is not KineticBlock block ||
            block.HasShaftTowards(GetState(), side))
            return null;
        return new FilterSlot(side, SlotHeight, SlotDepth, 0.0f);
    }

    void INumbered.OnNumberChanged()
    {
        Disconnect(GetState());
        RemoveSource();
        Connect();
        if (HasBracket && Speed != 0.0f)
            BrassAdvancements.SpeedController.AwardTo(this);
    }

    internal override bool Regulates(KineticBlockEntity other)
    {
        return other.Pos == Pos.Above() && GetState().GetBlock() is SpeedControllerBlock block &&
               SpeedControllerBlock.FindCogAxis(Level, Pos) is { } axis && axis != block.GetRotationAxis(GetState());
    }

    internal override float GetRegulatedSpeed(KineticBlockEntity cog, bool isForCog)
    {
        float wanted = isForCog ? GetCogSpeed(cog) : GetOwnSpeed(cog);
        float current = isForCog ? cog.TheoreticalSpeed : TheoreticalSpeed;
        if (wanted >= 0.0f && current >= 0.0f)
            return Math.Max(wanted, current);
        return wanted < 0.0f && current < 0.0f ? Math.Min(wanted, current) : wanted;
    }

    private float GetCogSpeed(KineticBlockEntity cog)
    {
        if (!Source.HasValue)
            return 0.0f;
        return Source == cog.Pos ? cog.TheoreticalSpeed : _target.Value;
    }

    private float GetOwnSpeed(KineticBlockEntity cog)
    {
        if (cog.TheoreticalSpeed == 0.0f)
            return 0.0f;
        return !Source.HasValue || Source == cog.Pos ? _target.Value : TheoreticalSpeed;
    }

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _target.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        _target.Save(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _target.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        _target.Save(tag);
        return base.Save(tag);
    }
}
