using System;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Steam;

public sealed class PoweredShaftBlockEntity : GeneratorBlockEntity
{
    private const string DirectionTag = "Direction";
    private const string WarmupTag = "Warmup";
    private const string EngineTag = "EnginePos";
    private const string PowerTag = "EnginePower";
    private const int WarmupTicks = 3;
    private const float SpeedStep = 16.0f;
    private const int PartialSteps = 4;
    private const int HighestPartialStep = 2;
    private const float HalfTurn = 180.0f;

    private BlockPos? _engine;
    private float _power;
    private int _direction = 1;
    private int _warmup = WarmupTicks;

    internal bool IsPowered => _power != 0.0f;

    internal DirectionAxis Axis => ((KineticBlock)GetState().GetBlock()).GetRotationAxis(GetState());

    protected override float GeneratedSpeed => IsPowered ? _direction * SpeedStep * Steps : 0.0f;

    private int Steps => 1 + (_power >= 1.0f
        ? PartialSteps - 1
        : Math.Min(HighestPartialStep, (int)MathF.Floor(_power * PartialSteps)));

    public override ulong GetType() => CreateSteam.PoweredShaftType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new PoweredShaftBlockEntity();
        Clone(copy);
        copy._engine = _engine;
        copy._power = _power;
        copy._direction = _direction;
        copy._warmup = _warmup;
        return copy;
    }

    protected override float GetCapacity(KineticBlock block) => block.StressCapacity * _power / Steps;

    public override void Tick()
    {
        base.Tick();
        if (_warmup > 0)
            _warmup--;
    }

    internal float GetAngle(float partialTicks)
    {
        DirectionAxis axis = Axis;
        float offset = RotationClock.GetOffset(axis, Pos) +
                       ((AxisMath.Along(axis, Pos) & 1) == 0 ? HalfTurn : 0.0f);
        return (RotationClock.GetTurned(Speed, partialTicks) + offset) % RotationClock.FullTurn;
    }

    internal bool IsPoweredBy(BlockPos engine) => _engine is { } offset && Pos - engine == offset;

    internal bool CanBePoweredBy(BlockPos engine) => _warmup == 0 && (_engine == null || IsPoweredBy(engine));

    internal void Power(BlockPos engine, int direction, float power)
    {
        _engine = Pos - engine;
        if (power == _power && direction == _direction)
            return;
        _power = power;
        _direction = direction;
        UpdateGeneratedSpeed();
    }

    internal void Release(BlockPos engine)
    {
        if (!IsPoweredBy(engine))
            return;
        _engine = null;
        _power = 0.0f;
        _direction = 0;
        UpdateGeneratedSpeed();
    }

    private protected override void AddGoggleInfo(InfoText text)
    {
    }

    internal void AddEngineInfo(InfoText text) => base.AddGoggleInfo(text);

    public override void FromClientTag(CompoundTag tag)
    {
        base.FromClientTag(tag);
        Read(tag);
    }

    public override CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        return base.ToClientTag(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        Write(tag);
        return base.Save(tag);
    }

    private void Read(CompoundTag tag)
    {
        _direction = tag.GetInt(DirectionTag);
        _warmup = tag.GetInt(WarmupTag);
        _engine = tag.Contains(EngineTag) ? NbtUtils.ReadBlockPos(tag.GetCompound(EngineTag)) : null;
        _power = tag.GetFloat(PowerTag);
    }

    private void Write(CompoundTag tag)
    {
        tag.PutInt(DirectionTag, _direction);
        if (_warmup > 0)
            tag.PutInt(WarmupTag, _warmup);
        if (_engine is not { } engine)
            return;
        tag.Put(EngineTag, NbtUtils.WriteBlockPos(engine));
        tag.PutFloat(PowerTag, _power);
    }
}
