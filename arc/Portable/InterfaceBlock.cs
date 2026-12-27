using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Portable;

public sealed class InterfaceBlock : TurnableBlock, IEntityBlock
{
    private const int ConnectedSignal = 15;

    private static readonly BoxShape s_shape = new((0, 0, 0, 16, 14, 16));

    private readonly bool _isForFluids;

    public InterfaceBlock(bool isForFluids) : base(isForFluids ? Material.Metal : Material.Stone)
    {
        _isForFluids = isForFluids;
        BlockEntity = true;
    }

    public BlockEntity NewBlockEntity(Level level, int data)
    {
        return _isForFluids
            ? CreateActors.FluidInterfaceType.Instantiate()
            : CreateActors.ItemInterfaceType.Instantiate();
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = FacingOf(state);
        return s_shape.GetOutline(facing, AxisMath.Across(facing.Axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        Direction facing = FacingOf(state);
        s_shape.Collide(pos, entityBox, collidingBoxes, facing, AxisMath.Across(facing.Axis, true));
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return direction == FacingOf(state).GetOpposite() ? BlockFaceShape.Solid : BlockFaceShape.Undefined;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as InterfaceBlockEntity)?.CheckPower();
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is InterfaceBlockEntity { IsConnected: true } ? ConnectedSignal : 0;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }
}
