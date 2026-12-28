using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Generators;

public sealed class CreativeMotorBlockEntity : GeneratorBlockEntity, INumbered
{
    private const int StartSpeed = 16;
    private const float SlotDepth = 12.5f;

    private static readonly NumberRange s_range = new("create.kinetics.creative_motor.rotation_speed",
        "create.generic.unit.rpm", KineticSettings.FastestSpeed)
    {
        Sides = TurnDirections.Sides, CopyKey = CopyKeys.Speed
    };

    private readonly NumberSetting _speed = new(s_range, StartSpeed);

    NumberSetting INumbered.Number => _speed;

    bool INumbered.NeedsWrench => false;

    private Direction Facing => FacingKineticBlock.FacingOf(GetState());

    protected override float GeneratedSpeed
    {
        get
        {
            if (GetState().GetBlock() is not CreativeMotorBlock)
                return 0.0f;
            return AxisMath.IsPositive(Facing) ? _speed.Value : -_speed.Value;
        }
    }

    public override ulong GetType() => CreateMod.CreativeMotorType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CreativeMotorBlockEntity();
        Clone(copy);
        copy._speed.Set(_speed.Value);
        return copy;
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        Direction facing = Facing;
        if (side.Axis == facing.Axis || side == Direction.Down && facing.Axis != DirectionAxis.Y)
            return null;
        return FilterSlot.Centred(side, SlotDepth, facing.GetOpposite()).Moved(facing, -1.0f);
    }

    void INumbered.OnNumberChanged() => UpdateGeneratedSpeed();

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        _speed.Load(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        _speed.Save(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _speed.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        _speed.Save(tag);
        return base.Save(tag);
    }
}
