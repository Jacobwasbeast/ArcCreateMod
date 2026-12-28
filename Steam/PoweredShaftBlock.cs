using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Steam;

public sealed class PoweredShaftBlock : AxisKineticBlock
{
    private static readonly BoxShape s_shape = new((4.0, 0.0, 4.0, 12.0, 16.0, 12.0));

    public PoweredShaftBlock() : base(Material.Stone)
    {
    }

    internal BlockState GetState(DirectionAxis axis) => DefaultBlockState.SetValue(Axis, axis);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateSteam.PoweredShaftType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        DirectionAxis axis = state.GetValue(Axis);
        return s_shape.GetOutline(AxisMath.Positive(axis), AxisMath.Across(axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        DirectionAxis axis = state.GetValue(Axis);
        s_shape.Collide(pos, entityBox, collidingBoxes, AxisMath.Positive(axis), AxisMath.Across(axis, true));
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (!IsPowered(level, pos, state.GetValue(Axis)))
            level.SetBlock(pos, CreateMod.Shaft.GetState(state.GetValue(Axis)), UpdateAll, false);
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(CreateMod.Shaft);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateMod.Shaft);
    }

    internal static bool IsPowered(Level level, BlockPos pos, DirectionAxis axis)
    {
        foreach (Direction side in Direction.Values)
        {
            BlockPos enginePos = pos.Relative(side, SteamEngineBlock.ShaftDistance);
            BlockState engine = level.GetBlockState(enginePos);
            if (engine.GetBlock() is SteamEngineBlock && SteamEngineBlock.GetShaftPos(engine, enginePos) == pos &&
                SteamEngineBlock.CanTurn(engine, axis))
                return true;
        }

        return false;
    }
}
