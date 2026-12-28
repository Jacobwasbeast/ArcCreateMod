using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Flywheels;

public sealed class FlywheelBlock : AxisKineticBlock
{
    private static readonly BoxShape s_shape = new((0, 6, 0, 16, 10, 16), (5, 0, 5, 11, 16, 11));

    public FlywheelBlock() : base(Material.Metal)
    {
    }

    internal override (float From, float To) SpinRing => (1.75f, 2.0f);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.FlywheelType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        DirectionAxis axis = GetRotationAxis(state);
        return s_shape.GetOutline(AxisMath.Positive(axis), AxisMath.Across(axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        DirectionAxis axis = GetRotationAxis(state);
        s_shape.Collide(pos, entityBox, collidingBoxes, AxisMath.Positive(axis), AxisMath.Across(axis, true));
    }
}
