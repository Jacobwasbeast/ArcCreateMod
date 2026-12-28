using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Generators;

public sealed class HandCrankBlockEntity : GeneratorBlockEntity
{
    private const string TurningTag = "InUse";
    private const string BackwardsTag = "Backwards";
    private const int TicksPerTurn = 10;
    private const float Easing = 0.25f;
    private const float DegreesPerTick = 0.3f;
    private const float FullTurn = 360.0f;
    private int _turning;
    private bool _backwards;
    private float _angle;
    private float _step;

    public override ulong GetType() => CreateMod.HandCrankType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new HandCrankBlockEntity();
        Clone(copy);
        return copy;
    }

    protected override float GeneratedSpeed
    {
        get
        {
            if (_turning == 0 || GetState().GetBlock() is not HandCrankBlock)
                return 0.0f;
            bool positive = AxisMath.IsPositive(FacingKineticBlock.FacingOf(GetState()));
            return positive != _backwards ? HandCrankBlock.TurnSpeed : -HandCrankBlock.TurnSpeed;
        }
    }

    internal void Turn(bool backwards)
    {
        bool changed = _turning == 0 || backwards != _backwards;
        _turning = TicksPerTurn;
        _backwards = backwards;
        if (changed)
            UpdateGeneratedSpeed();
    }

    internal float GetAngle(float partialTicks) => _angle + _step * partialTicks;

    protected override void TickClient()
    {
        _step += (Speed * DegreesPerTick - _step) * Easing;
        _angle = (_angle + _step) % FullTurn;
    }

    protected override void TickServer()
    {
        base.TickServer();
        if (_turning > 0 && --_turning == 0)
            UpdateGeneratedSpeed();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _turning = tag.GetInt(TurningTag);
        _backwards = tag.GetBoolean(BackwardsTag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        tag.PutInt(TurningTag, _turning);
        tag.PutBoolean(BackwardsTag, _backwards);
        return tag;
    }
}
