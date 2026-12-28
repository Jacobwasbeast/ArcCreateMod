using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Fluids.Tanks;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Steam;

public sealed class SteamEngineBlockEntity : BlockEntity, INumbered, ITickable, IGoggleInfo
{
    private const float SlotDepth = 14.5f;
    private const float HalfTurn = 180.0f;
    private const float PuffAngle = 75.0f;

    private readonly NumberSetting _direction = new(TurnDirections.Range, TurnDirections.Clockwise);
    private float _lastAngle;

    NumberSetting INumbered.Number => _direction;

    bool INumbered.NeedsWrench => false;

    public override ulong GetType() => CreateSteam.EngineType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new SteamEngineBlockEntity();
        Clone(copy);
        copy._direction.Set(_direction.Value);
        return copy;
    }

    public override void Tick()
    {
        BlockState state = Level.GetBlockState(Pos);
        if (state.GetBlock() is not SteamEngineBlock || FindShaft(state) is not { } shaft)
            return;
        BlockPos tankPos = Pos.Relative(SteamEngineBlock.GetUp(state).GetOpposite());
        TankBlockEntity tank = Level.GetBlockEntity(tankPos) is TankBlockEntity { IsCreative: false } part
            ? part.Controller
            : null;
        if (tank == null)
        {
            if (!Level.IsClientSide && shaft.IsPoweredBy(Pos) && Level.HasChunkAt(tankPos))
                shaft.Power(Pos, 0, 0.0f);
            return;
        }

        if (Level.IsClientSide)
            Puff(state, shaft, tank.Boiler);
        else
            Power(state, shaft, tank.Boiler.Efficiency);
    }

    internal PoweredShaftBlockEntity FindShaft(BlockState state)
    {
        BlockPos pos = SteamEngineBlock.GetShaftPos(state, Pos);
        return Level.GetBlockEntity(pos) is PoweredShaftBlockEntity shaft && shaft.CanBePoweredBy(Pos) ? shaft : null;
    }

    internal float? FindAngle(BlockState state, PoweredShaftBlockEntity shaft, float partialTicks)
    {
        Direction up = SteamEngineBlock.GetUp(state);
        DirectionAxis axis = shaft.Axis;
        if (axis == up.Axis)
            return null;
        bool isFlipped = axis != DirectionAxis.Y && (up.Axis == DirectionAxis.X) != AxisMath.IsPositive(up);
        if (axis == DirectionAxis.X && up == Direction.Down)
            isFlipped = !isFlipped;
        float angle = shaft.GetAngle(partialTicks);
        return isFlipped ? -angle : angle;
    }

    private void Power(BlockState state, PoweredShaftBlockEntity shaft, float efficiency)
    {
        if (efficiency > 0.0f)
            CopperAdvancements.SteamEngine.AwardTo(this);
        Direction up = SteamEngineBlock.GetUp(state);
        if (up.Axis == DirectionAxis.Y)
            up = SteamEngineBlock.GetHorizontal(state);
        DirectionAxis axis = shaft.Axis;
        int direction = efficiency == 0.0f || axis == DirectionAxis.Y || AxisMath.IsPositive(up) ? 1 : -1;
        if (axis == DirectionAxis.Z)
            direction = -direction;
        if (_direction.Value == TurnDirections.CounterClockwise)
            direction = -direction;
        if (shaft.Source.HasValue && shaft.TheoreticalSpeed * direction < 0.0f)
        {
            _direction.Set(TurnDirections.CounterClockwise - _direction.Value);
            Level.BlockEntityChanged(Pos, this);
            this.Sync();
            direction = -direction;
        }

        shaft.Power(Pos, direction, efficiency);
    }

    private void Puff(BlockState state, PoweredShaftBlockEntity shaft, Boiler boiler)
    {
        if (!shaft.IsPoweredBy(Pos) || !shaft.IsPowered || shaft.Speed == 0.0f ||
            FindAngle(state, shaft, 0.0f) is not { } angle)
            return;
        angle += angle < 0.0f ? PuffAngle - HalfTurn : RotationClock.FullTurn - PuffAngle;
        angle %= RotationClock.FullTurn;
        bool hasTurned = angle >= 0.0f
            ? _lastAngle > HalfTurn && angle < HalfTurn
            : _lastAngle < -HalfTurn && angle > -HalfTurn;
        _lastAngle = angle;
        if (!hasTurned)
            return;
        Direction up = SteamEngineBlock.GetUp(state);
        boiler.Sounds.Add(Pos, up);
        SteamJets.Emit(Level, Pos, up);
    }

    FilterSlot? INumbered.FindNumberSlot(Direction side)
    {
        BlockState state = Level.GetBlockState(Pos);
        Direction up = SteamEngineBlock.GetUp(state);
        if (side.Axis == up.Axis || side.Axis == SteamEngineBlock.GetNarrowAxis(state) ||
            FindShaft(state) is { Source: not null })
            return null;
        return FilterSlot.Centred(side, SlotDepth, up.GetOpposite()).Moved(up, 1.0f);
    }

    void IGoggleInfo.AddGoggleInfo(InfoText text) => FindShaft(Level.GetBlockState(Pos))?.AddEngineInfo(text);

    void INumbered.OnNumberChanged()
    {
    }

    public void FromClientTag(CompoundTag tag) => _direction.Load(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        _direction.Save(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _direction.Load(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        _direction.Save(tag);
        return base.Save(tag);
    }
}
