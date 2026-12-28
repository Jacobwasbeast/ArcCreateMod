using System.Collections.Generic;
using System.Globalization;
using ArcCreate.Equipment.Goggles.Info;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Pistons;

public sealed class PistonPoleBlock : TurnableBlock, IInfoBlock
{
    private static readonly BoxShape s_shape = new((6, 0, 6, 10, 16, 10));

    public PistonPoleBlock() : base(Material.Wood)
    {
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, direction.GetOpposite());
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction facing = FacingOf(state);
        return s_shape.GetOutline(facing, AxisMath.Across(facing.Axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, GetShape(state, level, pos));
    }

    public override bool PlayerWillDestroy(Level level, BlockPos pos, BlockState state, Player player)
    {
        if (!level.IsClientSide)
            PistonLine.Collapse(level, pos, FacingOf(state).Axis, !player.Abilities.Instabuild);
        return base.PlayerWillDestroy(level, pos, state, player);
    }

    void IInfoBlock.AddGoggleInfo(Level level, BlockPos pos, BlockState state, InfoText text)
    {
        if (PistonLine.FindPoleLength(level, pos, FacingOf(state).Axis) is { } length)
            text.Add().Tell("create.gui.goggles.pole_length").Say(" " + length.ToString(CultureInfo.InvariantCulture));
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }
}
