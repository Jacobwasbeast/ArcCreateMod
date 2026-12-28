using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Turntables;

public sealed class TurntableBlock : KineticBlock
{
    private const float DegreesPerTick = 0.3f;
    private const float FastestCarry = 16.0f;
    private const int IdleTicks = 20;
    private const double Top = 0.5;

    private static readonly BoxShape s_shape = new((1, 4, 1, 15, 8, 15), (5, 0, 5, 11, 4, 11));

    public TurntableBlock() : base(Material.Wood)
    {
    }

    public override DirectionAxis GetRotationAxis(BlockState state) => DirectionAxis.Y;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == Direction.Down;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.TurntableType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shape.GetOutline(Direction.UP, DirectionAxis.X);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_shape.Collide(pos, entityBox, collidingBoxes, Direction.UP, DirectionAxis.X);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!entity.OnGround || entity.Yd > 0.0 || entity.Y < pos.Y + Top ||
            level.GetBlockEntity(pos) is not TurntableBlockEntity { Speed: not 0.0f } table)
            return;
        float turn = table.Speed * DegreesPerTick;
        if (entity is Player)
        {
            if (level.IsClientSide && level.GetBlockState(new BlockPos(entity)) != state)
                Carry(pos, entity, Math.Clamp(turn, -FastestCarry, FastestCarry));
            return;
        }

        if (!level.IsClientSide)
            Turn(entity, turn);
    }

    private static void Carry(BlockPos pos, Entity entity, float degrees)
    {
        double x = entity.X - (pos.X + 0.5);
        double z = entity.Z - (pos.Z + 0.5);
        (float sin, float cos) = MathF.SinCos(degrees * MathF.PI / 180.0f);
        entity.Xd += x * cos + z * sin - x;
        entity.Zd += z * cos - x * sin - z;
        entity.HurtMarked = true;
    }

    private static void Turn(Entity entity, float degrees)
    {
        if (entity is LivingEntity living)
        {
            float facing = living.YHeadRot - degrees;
            living.NoActionTime = IdleTicks;
            living.SetYBodyRot(facing);
            living.SetYHeadRot(facing);
            living.OnGround = false;
            living.HurtMarked = true;
        }

        entity.YRot -= degrees;
    }
}
