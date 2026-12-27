using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Generators;

public sealed class CreativeMotorBlockEntity : GeneratorBlockEntity
{
    private const string ChosenSpeedTag = "ScrollValue";
    private const int StartSpeed = 16;
    private int _chosenSpeed = StartSpeed;

    public override ulong GetType() => CreateMod.CreativeMotorType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new CreativeMotorBlockEntity();
        Clone(copy);
        copy._chosenSpeed = _chosenSpeed;
        return copy;
    }

    protected override float GeneratedSpeed
    {
        get
        {
            if (GetState().GetBlock() is not CreativeMotorBlock)
                return 0.0f;
            return AxisMath.IsPositive(FacingKineticBlock.FacingOf(GetState())) ? _chosenSpeed : -_chosenSpeed;
        }
    }

    internal void ChangeSpeed(bool reverse)
    {
        if (reverse)
            _chosenSpeed = -_chosenSpeed;
        else if (System.Math.Abs(_chosenSpeed) >= RotationPropagator.MaxSpeed)
            _chosenSpeed = System.Math.Sign(_chosenSpeed) * StartSpeed;
        else
            _chosenSpeed *= 2;
        UpdateGeneratedSpeed();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        if (tag.Contains(ChosenSpeedTag))
            _chosenSpeed = tag.GetInt(ChosenSpeedTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(ChosenSpeedTag, _chosenSpeed);
        return tag;
    }
}
