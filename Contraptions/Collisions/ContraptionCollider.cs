using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Collisions;

internal sealed class ContraptionCollider
{
    private const double SearchReach = 2.0;
    private const double SearchDepth = 32.0;
    private const double PlayerShortening = 2.0 / 16.0;
    private const double Tolerance = 1.0E-7;
    private const double SlimeBounce = 0.8;
    private const double BedBounce = 0.66 * SlimeBounce;
    private const double LeastBounce = 0.1;
    private const float OrdinaryFriction = 0.6f;
    private const double PushTolerance = 1.0 / 128.0;
    private const double ClimbLift = 0.1;
    private const float LimbFactor = 4.0f;
    private const float SoundRange = 16.0f;

    private readonly ContinuousCollider _collider = new();
    private readonly List<Entity> _nearby = new();

    internal static Action<Entity, Vector3d, float> SendMotion { get; set; } = (player, motion, limbSwing) => { };

    internal void Collide(ContraptionEntity contraption, IReadOnlyList<ContraptionEntity> loaded)
    {
        if (contraption.Contraption == null || contraption.Removed)
            return;
        AABB reach = contraption.BoundingBox.Grow(SearchReach).Expand(0.0, SearchDepth, 0.0);
        contraption.Level.GetEntities(contraption, reach, _nearby);
        if (_nearby.Count == 0)
            return;
        ContraptionRotation rotation = contraption.Rotation;
        foreach (Entity entity in _nearby)
            if (contraption.CanCollideWith(entity) && IsHandledHere(entity))
                Collide(contraption, entity, rotation, RiderCarry.Find(loaded, contraption, entity));
        _nearby.Clear();
    }

    private static bool IsHandledHere(Entity entity)
    {
        if (entity is not Player player)
            return entity.IsAlive();
        if (entity is ServerPlayer onServer)
            onServer.Connection.AboveGroundTickCount = 0;
        return player.Level.IsClientSide && player.IsLocalPlayer() && player.IsAlive();
    }

    private void Collide(ContraptionEntity contraption, Entity entity, ContraptionRotation rotation,
        RiderCarry other)
    {
        bool isPlayer = entity is Player;
        AABB box = entity.BoundingBox;
        var start = new Vector3d(entity.X, entity.Y, entity.Z);
        var motion = new Vector3d(entity.Xd, entity.Yd, entity.Zd);
        double height = box.MaxY - box.MinY;
        double shortened = isPlayer && height > 1.0 ? height - PlayerShortening : height;
        var middle = new Vector3d(0.0, height * 0.5, 0.0);
        bool isCarried = contraption.IsCarrying(entity);
        Vector3d carry = isCarried ? contraption.GetMotionAt(start) with { Y = 0.0 } : other.Motion;
        Vector3d placed = other.IsDone ? start : start + carry;
        Vector3d approach = isCarried ? new Vector3d(0.0, contraption.Moved.Y, 0.0) : contraption.Moved - carry;
        Vector3d local = rotation.TurnToLocal(placed + middle - contraption.Anchor - Vector3d.Half) + Vector3d.Half -
                         new Vector3d(0.0, (height - shortened) * 0.5, 0.0);
        var extents = new Vector3d((box.MaxX - box.MinX) * 0.5 + Tolerance, shortened * 0.5 + Tolerance,
            (box.MaxZ - box.MinZ) * 0.5 + Tolerance);
        Vector3d localMotion = rotation.ToLocal.Transform(motion - approach);
        CollisionResponse response = _collider.Collide(contraption.Contraption.Colliders, local, extents,
            rotation.ToLocal, localMotion, entity.MaxUpStep, !rotation.IsTilted);
        Resolve(contraption, entity, rotation, response, localMotion, other);
    }

    private static void Resolve(ContraptionEntity contraption, Entity entity, ContraptionRotation rotation,
        CollisionResponse response, Vector3d localMotion, RiderCarry other)
    {
        var motion = new Vector3d(entity.Xd, entity.Yd, entity.Zd);
        Vector3d unlimited = motion;
        Vector3d carried = contraption.Moved;
        bool isPushed = response.Push != Vector3d.Zero;
        bool isUpcoming = response.Time != 1.0;
        bool onSurface = response.IsOnSurface;
        Vector3d allowed = rotation.ToLocal.TransformTransposed(localMotion * response.Time) + carried;
        Vector3d push = rotation.TurnToWorld(response.Push);
        Vector3d normal = rotation.TurnToWorld(response.Normal).Normalize();
        double bounce = 0.0;
        double slide = 0.0;
        if (response.Location != Vector3d.Zero)
        {
            if (FindBlock(contraption, new Vector3d(entity.X, entity.Y, entity.Z)) is { } inside &&
                IsClimbable(inside.State))
            {
                onSurface = true;
                push += new Vector3d(0.0, ClimbLift, 0.0);
            }

            if (FindBlock(contraption, FindContact(entity, rotation, response, isUpcoming ? allowed.Y : 0.0)) is
                { } touched)
            {
                Block block = touched.State.GetBlock();
                if (!entity.Level.IsClientSide)
                    MovedInteraction.Of(touched.State)?.Touch(contraption, touched, entity);
                if (entity.GetVehicle() == contraption)
                    return;
                bounce = block == Blocks.SlimeBlock ? SlimeBounce : block is BedBlock ? BedBounce : 0.0;
                slide = System.Math.Max(0.0f, block.Friction - OrdinaryFriction);
            }
        }

        bool collides = isPushed || isUpcoming;
        if (bounce > 0.0 && normal != Vector3d.Zero && collides && Bounce(contraption, entity, normal, bounce))
            return;
        if (isUpcoming)
            motion = motion with { Y = allowed.Y };
        if (isPushed)
            motion = StopAgainst(motion, push, carried.Y);
        if (bounce == 0.0 && slide > 0.0 && normal != Vector3d.Zero && collides && rotation.IsTilted)
            motion = Slide(motion, unlimited, normal, slide);
        SetMotion(entity, motion);
        if (isPushed || onSurface)
            Settle(contraption, entity, push, motion, onSurface, bounce != 0.0 || slide == 0.0, rotation.IsTilted,
                other);
    }

    private static Vector3d FindContact(Entity entity, ContraptionRotation rotation, CollisionResponse response,
        double lift)
    {
        AABB box = entity.BoundingBox;
        var centre = new Vector3d((box.MinX + box.MaxX) * 0.5, (box.MinY + box.MaxY) * 0.5,
            (box.MinZ + box.MaxZ) * 0.5);
        return rotation.TurnToWorld(response.Location) + (new Vector3d(entity.X, entity.Y, entity.Z) + centre) * 0.5 +
               new Vector3d(0.0, lift, 0.0);
    }

    private static MovedBlock FindBlock(ContraptionEntity contraption, Vector3d world)
    {
        BlockPos local = contraption.ToLocal(world, 0.0f).ToBlockPos();
        return contraption.Contraption.Blocks.TryGetValue(local, out MovedBlock block) ? block : null;
    }

    private static bool IsClimbable(BlockState state)
    {
        Block block = state.GetBlock();
        return block == Blocks.Ladder || block == Blocks.Vine || block == Blocks.Scaffolding || block.Climbable;
    }

    private static Vector3d StopAgainst(Vector3d motion, Vector3d push, double carriedUp)
    {
        double x = motion.X;
        double y = motion.Y;
        double z = motion.Z;
        if (System.Math.Abs(push.X) > PushTolerance && x * push.X < 0.0)
            x = 0.0;
        if (y * push.Y < 0.0)
            y = carriedUp;
        if (System.Math.Abs(push.Z) > PushTolerance && z * push.Z < 0.0)
            z = 0.0;
        return new Vector3d(x, y, z);
    }

    private static Vector3d Slide(Vector3d motion, Vector3d unlimited, Vector3d normal, double slide)
    {
        double steepness = System.Math.Sqrt(normal.X * normal.X + normal.Z * normal.Z) * 1.25;
        var falling = new Vector3d(0.0, unlimited.Y * 0.9 - 0.01, 0.0);
        Vector3d down = normal.Cross(falling.Cross(normal)).Normalize();
        return new Vector3d(motion.X * 0.85, 0.0, motion.Z * 0.85) +
               down * ((0.2 + slide) * falling.Length * steepness) +
               new Vector3d(0.0, -0.1 - normal.Y * 0.125, 0.0);
    }

    private static void Settle(ContraptionEntity contraption, Entity entity, Vector3d push, Vector3d motion,
        bool onSurface, bool canWalk, bool isTilted, RiderCarry other)
    {
        Vector3d allowed = WorldMovement.Limit(entity, push);
        entity.SetPos(entity.X + allowed.X, entity.Y + allowed.Y, entity.Z + allowed.Z);
        entity.HurtMarked = true;
        motion = contraption.Strike(entity, motion, other.Motion);
        Vector3d carried = other.IsDone ? other.Motion : Vector3d.Zero;
        if (onSurface)
        {
            contraption.MarkTouching(entity);
            entity.FallDistance = 0.0f;
            if (canWalk)
                entity.OnGround = true;
            if (entity is ItemEntity && (canWalk || !isTilted))
                motion = new Vector3d(motion.X * 0.5, motion.Y, motion.Z * 0.5);
        }

        if (onSurface && !other.IsDone)
        {
            carried = contraption.GetMotionAt(new Vector3d(entity.X, entity.Y, entity.Z));
            allowed = WorldMovement.Limit(entity, carried);
            entity.SetPos(entity.X + allowed.X, entity.Y, entity.Z + allowed.Z);
        }

        SetMotion(entity, motion);
        if (entity is not Player)
            return;
        double walkedX = entity.X - entity.Xo - carried.X;
        double walkedZ = entity.Z - entity.Zo - carried.Z;
        SendMotion(entity, motion,
            MathF.Min(1.0f, (float)System.Math.Sqrt(walkedX * walkedX + walkedZ * walkedZ) * LimbFactor));
    }

    private static bool Bounce(ContraptionEntity contraption, Entity entity, Vector3d normal, double factor)
    {
        if (entity.IsSneaking())
            return false;
        var motion = new Vector3d(entity.Xd, entity.Yd, entity.Zd);
        Vector3d relative = motion - contraption.GetMotionAt(new Vector3d(entity.X, entity.Y, entity.Z));
        Vector3d change = normal * (factor * 2.0 * relative.Dot(normal));
        if (change.LengthSquared < LeastBounce)
            return false;
        SetMotion(entity, motion - change);
        entity.Level.PlaySound(entity as Player, entity.X, entity.Y, entity.Z, SoundEvents.SlimeFall,
            SoundSource.Blocks, 0.5f, 1.0f, SoundRange);
        return true;
    }

    private static void SetMotion(Entity entity, Vector3d motion)
    {
        entity.Xd = motion.X;
        entity.Yd = motion.Y;
        entity.Zd = motion.Z;
    }
}
