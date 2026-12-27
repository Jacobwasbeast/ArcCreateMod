using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone.Pistons;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;
using GamePistonHead = ConsolesForever.Blocks.Redstone.Pistons.PistonHeadBlock;

namespace ArcCreate.Contraptions.Pistons;

public sealed class PistonHeadBlock : TurnableBlock
{
    private const int StickyBit = 8;
    private const int FacingMask = 7;

    private static readonly BoxShape s_shape = new((0, 12, 0, 16, 16, 16), (6, 0, 6, 10, 12, 10));

    private readonly Block _pole;

    public PistonHeadBlock(Block pole) : base(Material.Wood)
    {
        _pole = pole;
        RegisterDefaultState(DefaultBlockState.SetValue(Type, GamePistonHead.PistonTypeNormal));
    }

    private static AbstractProperty<PistonType> Type => GamePistonHead.Type;

    internal static bool IsSticky(BlockState state) => state.GetValue(Type) == GamePistonHead.PistonTypeSticky;

    internal BlockState GetState(Direction facing, bool isSticky)
    {
        return DefaultBlockState.SetValue(Facing, facing)
            .SetValue(Type, isSticky ? GamePistonHead.PistonTypeSticky : GamePistonHead.PistonTypeNormal);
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

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(_pole);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(Item.ByBlock(_pole));
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!level.IsClientSide)
            PistonLine.Collapse(level, pos, FacingOf(state).Axis, !player.Abilities.Instabuild);
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockState GetBlockState(int data)
    {
        return GetState(Direction.From3DDataValue(data & FacingMask), (data & StickyBit) != 0);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return base.ConvertBlockStateToLegacyData(state) | (IsSticky(state) ? StickyBit : 0);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Type }, 2);
    }
}
