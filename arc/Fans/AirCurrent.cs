using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Fans.Treatments;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Fans;

internal sealed class AirCurrent
{
    private const float ShortestReach = 0.25f;
    private const int SearchInterval = 5;
    private const float Push = 512.0f;
    private const float SneakingPush = 4096.0f;
    private const float MaxPush = 5.0f;
    private const double Response = 1.0 / 8.0;

    private readonly FanBlockEntity _fan;
    private readonly List<AirTreatment> _treatments = new();
    private readonly List<Entity> _caught = new();
    private readonly List<(BlockEntity Entity, IAirTarget Target, AirTreatment Treatment)> _targets = new();
    private AABB _bounds;
    private int _untilSearch;

    internal AirCurrent(FanBlockEntity fan)
    {
        _fan = fan;
    }

    internal float Reach { get; private set; }
    internal Direction Direction { get; private set; }
    internal static Func<float> FindParticleChance { get; set; }

    internal bool IsPushing { get; private set; }
    internal Direction Flow => IsPushing ? Direction : Direction.GetOpposite();

    internal void Rebuild()
    {
        _treatments.Clear();
        _caught.Clear();
        _targets.Clear();
        _untilSearch = 0;
        _bounds = null;
        Reach = 0.0f;
        if (_fan.Speed == 0.0f)
            return;
        Direction = _fan.Facing;
        IsPushing = _fan.IsPushing;
        Reach = AirReach.Measure(_fan.Level, _fan.Pos, Direction, _fan.FreeReach);
        FindTreatments((int)MathF.Ceiling(Reach));
        FindTargets();
        if (Reach >= ShortestReach)
            _bounds = MakeBounds(Reach);
    }

    internal void Tick()
    {
        if (_bounds == null)
            return;
        Level level = _fan.Level;
        if (level.IsClientSide && level.Random.NextFloat() < FindParticleChance())
            Show(level);
        foreach ((BlockEntity entity, IAirTarget target, AirTreatment treatment) in _targets)
            if (!entity.IsRemoved() && target.Treat(treatment))
                AndesiteAdvancements.FanProcessing.AwardTo(_fan);
        if (_untilSearch-- <= 0)
        {
            _untilSearch = SearchInterval;
            level.GetEntities(null, _bounds, _caught);
        }

        for (int i = _caught.Count - 1; i >= 0; i--)
        {
            Entity entity = _caught[i];
            if (!entity.IsAlive() || !entity.BoundingBox.Intersects(_bounds) ||
                entity is Player { Abilities: { Flying: true, Instabuild: true } })
                _caught.RemoveAt(i);
            else
                Blow(level, entity);
        }
    }

    internal AirTreatment TreatmentAt(double distance)
    {
        if (distance < 0.0 || distance > Reach || _treatments.Count == 0)
            return null;
        return _treatments[Math.Min((int)distance, _treatments.Count - 1)];
    }

    internal double DistanceTo(double x, double y, double z)
    {
        BlockPos pos = _fan.Pos;
        double along = (x - pos.X - 0.5) * Direction.StepX + (y - pos.Y - 0.5) * Direction.StepY +
                       (z - pos.Z - 0.5) * Direction.StepZ;
        return along - 0.5;
    }

    private void FindTreatments(int blocks)
    {
        for (int i = 0; i < blocks; i++)
            _treatments.Add(null);
        AirTreatment carried = null;
        for (int i = 0; i < blocks; i++)
        {
            int index = IsPushing ? i : blocks - 1 - i;
            carried = AirTreatments.At(_fan.Level, _fan.Pos.Relative(Direction, index + 1)) ?? carried;
            _treatments[index] = carried;
        }
    }

    private void FindTargets()
    {
        for (int i = 0; i < _treatments.Count; i++)
        {
            if (_treatments[i] == null)
                continue;
            BlockPos pos = _fan.Pos.Relative(Direction, i + 1);
            AddTarget(pos, _treatments[i]);
            if (Direction.Axis != DirectionAxis.Y)
                AddTarget(pos.Below(), _treatments[i]);
        }
    }

    private void AddTarget(BlockPos pos, AirTreatment treatment)
    {
        BlockEntity entity = _fan.Level.GetBlockEntity(pos);
        if (entity is IAirTarget target)
            _targets.Add((entity, target, treatment));
    }

    private AABB MakeBounds(float reach)
    {
        BlockPos pos = _fan.Pos;
        return AABB.NewPermanent(Near(pos.X, Direction.StepX, reach), Near(pos.Y, Direction.StepY, reach),
            Near(pos.Z, Direction.StepZ, reach), Far(pos.X, Direction.StepX, reach), Far(pos.Y, Direction.StepY, reach),
            Far(pos.Z, Direction.StepZ, reach));
    }

    private static double Near(int block, int step, float reach)
    {
        return step switch
        {
            0 => block,
            > 0 => block + 1.0,
            _ => block - reach
        };
    }

    private static double Far(int block, int step, float reach)
    {
        return step switch
        {
            0 => block + 1.0,
            > 0 => block + 1.0 + reach,
            _ => block
        };
    }

    private void Show(Level level)
    {
        BlockPos pos = _fan.Pos;
        float offset = IsPushing ? 0.5f : Reach + 0.5f;
        level.AddParticle(CreateMod.AirFlow, pos.X + 0.5 + Direction.StepX * offset,
            pos.Y + 0.5 + Direction.StepY * offset, pos.Z + 0.5 + Direction.StepZ * offset, 0.0, 0.0, 0.0,
            new[] { pos.X, pos.Y, pos.Z });
    }

    private void Blow(Level level, Entity entity)
    {
        BlockPos pos = _fan.Pos;
        double x = entity.X - pos.X - 0.5;
        double y = entity.Y - pos.Y - 0.5;
        double z = entity.Z - pos.Z - 0.5;
        double push = Math.Abs(_fan.Speed) / (entity.IsSneaking() ? SneakingPush : Push) * Reach /
                      Math.Sqrt(x * x + y * y + z * z);
        entity.Xd += Math.Clamp(Flow.StepX * push - entity.Xd, -MaxPush, MaxPush) * Response;
        entity.Yd += Math.Clamp(Flow.StepY * push - entity.Yd, -MaxPush, MaxPush) * Response;
        entity.Zd += Math.Clamp(Flow.StepZ * push - entity.Zd, -MaxPush, MaxPush) * Response;
        entity.FallDistance = 0.0f;
        if (entity is ServerPlayer { Connection: not null } player)
            player.Connection.AboveGroundTickCount = 0;
        AirTreatment treatment = TreatmentAt(DistanceTo(entity.X, entity.Y, entity.Z));
        if (treatment == null)
            return;
        if (entity is not ItemEntity dropped)
            treatment.Affect(level, entity);
        else if (level.IsClientSide)
            treatment.ShowOnItem(level, entity.X, entity.Y, entity.Z);
        else if (DroppedItemAir.Advance(level, dropped, treatment))
            AndesiteAdvancements.FanProcessing.AwardTo(_fan);
    }
}
