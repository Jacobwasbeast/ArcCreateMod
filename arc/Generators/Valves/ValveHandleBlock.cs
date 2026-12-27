using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;

namespace ArcCreate.Generators.Valves;

public sealed class ValveHandleBlock : HandleBlock
{
    private static readonly BoxShape s_shape = new((5, 0, 5, 11, 4, 11), (1, 3, 1, 15, 8, 15));
    private readonly DyeColor _color;

    public ValveHandleBlock(DyeColor color) : base(Material.Metal)
    {
        _color = color;
    }

    internal string Name => (_color?.GetJavaName() ?? "copper") + "_valve_handle";

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.ValveHandleType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        Direction up = FacingOf(state);
        return s_shape.GetOutline(up, AxisMath.Across(up.Axis, true));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        Direction up = FacingOf(state);
        s_shape.Collide(pos, entityBox, collidingBoxes, up, AxisMath.Across(up.Axis, true));
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.Abilities.MayBuild;
    }

    internal static InteractionResult Use(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        ItemInstance held = player.GetItemInHand(hand);
        if (state.GetBlock() is not ValveHandleBlock handle || !player.Abilities.MayBuild ||
            held.GetItem() is WrenchItem && player.IsSneaking())
            return InteractionResult.Pass;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not ValveHandleBlockEntity entity)
            return InteractionResult.Success;
        DyeColor color = DyeItem.GetColor(held.GetItem());
        if (color == null || color == handle._color)
            entity.Turn(player.IsSneaking());
        else
            Paint(level, pos, FacingOf(state), color, entity);
        return InteractionResult.Success;
    }

    private static void Paint(Level level, BlockPos pos, Direction facing, DyeColor color,
        ValveHandleBlockEntity before)
    {
        ValveHandleBlock painted = System.Array.Find(CreateRotation.ValveHandles, handle => handle._color == color);
        level.SetBlockAndUpdate(pos, painted.DefaultBlockState.SetValue(Facing, facing));
        if (level.GetBlockEntity(pos) is ValveHandleBlockEntity entity)
            entity.CopyFrom(before);
    }
}
