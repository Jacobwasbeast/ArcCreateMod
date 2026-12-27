using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Decoration;
using ConsolesForever.Entities.Effects;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Belts;

internal sealed class BeltRiders
{
    private const int FlatGrace = 1;
    private const int SlopeGrace = 3;
    private const float SlowestSpeed = 1.0f;
    private const double Sunk = 0.25;
    private const double Top = 13.0 / 16.0;
    private const double WidestOffset = 0.75;
    private const float FastestCentering = 0.1f;
    private const float Centering = 4.0f;
    private const float BlockedSpeed = 0.5f;
    private const double LookAhead = 0.5;
    private const double SlowestClimb = 0.13;
    private const int SlownessTicks = 10;
    private const float MobStep = 1.0f;

    private readonly BeltBlockEntity _belt;
    private readonly List<BeltRider> _riders = new();
    private readonly List<Entity> _inTheWay = new();

    internal BeltRiders(BeltBlockEntity belt)
    {
        _belt = belt;
    }

    private Level Level => _belt.Level;

    internal static bool CanRide(Entity entity)
    {
        return entity.IsAlive() && entity is not Player { Abilities.Flying: true } &&
               !(entity is Player && entity.IsSneaking());
    }

    internal bool Contains(Entity entity) => Find(entity) != null;

    internal void Board(Entity entity, BlockPos pos, BeltPart part)
    {
        BeltRider rider = Find(entity);
        if (rider == null)
        {
            _riders.Add(new BeltRider(entity, pos, part));
            entity.OnGround = true;
        }
        else if (rider.TicksSinceTouch != 0 || pos == new BlockPos(entity))
        {
            rider.Touch(pos, part);
        }
    }

    internal void Tick()
    {
        int grace = _belt.Path.Slope.IsDiagonal ? SlopeGrace : FlatGrace;
        for (int i = _riders.Count - 1; i >= 0; i--)
        {
            BeltRider rider = _riders[i];
            if (!CanRide(rider.Entity) || rider.TicksSinceTouch > grace)
            {
                _riders.RemoveAt(i);
                continue;
            }

            rider.TicksSinceTouch++;
            if (IsMovedHere(rider.Entity))
                Carry(rider);
        }
    }

    private BeltRider Find(Entity entity)
    {
        foreach (BeltRider rider in _riders)
            if (rider.Entity == entity)
                return rider;
        return null;
    }

    private bool IsMovedHere(Entity entity)
    {
        return entity is Player player ? player.IsLocalPlayer() : !Level.IsClientSide;
    }

    private void Carry(BeltRider rider)
    {
        Entity entity = rider.Entity;
        BlockPos pos = rider.Pos;
        if (Math.Abs(_belt.Speed) < SlowestSpeed || entity.Y - Sunk < pos.Y || !IsOnlyOn(entity, pos))
            return;
        var living = entity as LivingEntity;
        bool isMob = living is not null and not Player;
        if (isMob)
            living.AddEffect(new MobEffectInstance(MobEffects.MovementSlowdown, SlownessTicks, 1, false, false),
                null);
        BeltPath path = _belt.Path;
        float speed = _belt.MoveSpeed;
        double offCentre = path.AlongX ? pos.Z + 0.5 - entity.Z : pos.X + 0.5 - entity.X;
        if (Math.Abs(offCentre) > WidestOffset)
            return;
        double x = path.Facing.StepX * speed;
        double z = path.Facing.StepZ * speed;
        bool onSlope = IsOnSlope(rider, entity.Y - pos.Y);
        bool up = onSlope && speed > 0.0f == (path.Slope.Rise > 0);
        double y = onSlope ? up ? Math.Abs(speed) : -Math.Abs(speed) : 0.0;
        if (living == null || (living.Zza == 0.0f && living.Xxa == 0.0f))
        {
            double centre = offCentre * Math.Min(Math.Abs(speed), FastestCentering) * Centering;
            x += path.AlongX ? 0.0 : centre;
            z += path.AlongX ? centre : 0.0;
        }

        if (Math.Abs(speed) < BlockedSpeed && IsBlocked(entity, x, y, z))
        {
            entity.Xd = entity.Yd = entity.Zd = 0.0;
            rider.TicksSinceTouch--;
            return;
        }

        float step = entity.MaxUpStep;
        if (isMob)
            entity.MaxUpStep = MobStep;
        entity.FallDistance = 0.0f;
        if (up)
            entity.Move(MoverType.Self, 0.0, -Math.Max(y, SlowestClimb), 0.0, false);
        entity.Move(MoverType.Self, x, 0.0, z, false);
        if (y < 0.0)
            entity.Move(MoverType.Self, 0.0, y, 0.0, false);
        entity.OnGround = true;
        entity.MaxUpStep = step;
        if (onSlope && IsOverBelt(entity))
            Launch(entity, x, y, z);
    }

    private bool IsOnlyOn(Entity entity, BlockPos pos)
    {
        BeltBlockEntity below = Level.GetBlockEntity(new BlockPos(entity)) as BeltBlockEntity;
        return Level.GetBlockEntity(pos) is BeltBlockEntity touched && (below == null || below == touched);
    }

    private bool IsOnSlope(BeltRider rider, double height)
    {
        BeltSlope slope = _belt.Path.Slope;
        if (!slope.IsDiagonal)
            return false;
        if (rider.Part == BeltPart.Middle || rider.Part == BeltPart.Pulley)
            return true;
        BeltPart upper = slope == BeltSlope.Upward ? BeltPart.End : BeltPart.Start;
        return rider.Part == upper ? height < Top : height > Top;
    }

    private bool IsBlocked(Entity entity, double x, double y, double z)
    {
        double scale = LookAhead / Math.Sqrt(x * x + y * y + z * z);
        x *= scale;
        y *= scale;
        z *= scale;
        AABB ahead = entity.BoundingBox.Move(x, y, z).Grow(-Math.Abs(x), -Math.Abs(y), -Math.Abs(z));
        _inTheWay.Clear();
        Level.GetEntities(entity, ahead, _inTheWay);
        foreach (Entity other in _inTheWay)
            if (other is not HangingEntity && !other.IsPassengerOfSameVehicle(entity))
                return true;
        return false;
    }

    private bool IsOverBelt(Entity entity)
    {
        var pos = new BlockPos(entity);
        return BeltBlock.IsBelt(Level.GetBlockState(pos)) || BeltBlock.IsBelt(Level.GetBlockState(pos.Below()));
    }

    private static void Launch(Entity entity, double x, double y, double z)
    {
        if (y > 0.0)
            entity.SetPos(entity.X, entity.Y + y, entity.Z);
        entity.Xd = x;
        entity.Yd = y;
        entity.Zd = z;
        entity.HurtMarked = true;
    }
}
