using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Regulators;

public sealed class SpeedControllerBlock : HorizontalAxisKineticBlock
{
    private static readonly BoxShape s_shape =
        new((0, 0, 0, 16, 4, 16), (1, 1, 1, 15, 13, 15), (0, 8, 0, 16, 14, 16));

    public SpeedControllerBlock() : base(Material.Metal)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateRotation.SpeedControllerType.Instantiate();
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_shape.GetOutline(Direction.UP, GetRotationAxis(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        s_shape.Collide(pos, entityBox, collidingBoxes, Direction.UP, GetRotationAxis(state));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return FindCogAxis(level, pos) is { } cog
            ? DefaultBlockState.SetValue(Axis, AxisMath.Across(cog, cog == DirectionAxis.Z))
            : base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
    }

    internal static DirectionAxis FindCogAxis(LevelSource level, BlockPos pos)
    {
        BlockState above = level.GetBlockState(pos.Above());
        if (CogOf(above) != CogSize.Large)
            return null;
        DirectionAxis axis = ((KineticBlock)above.GetBlock()).GetRotationAxis(above);
        return axis == DirectionAxis.Y ? null : axis;
    }
}
