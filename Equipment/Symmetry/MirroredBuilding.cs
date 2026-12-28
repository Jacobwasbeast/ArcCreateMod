using System;
using System.Collections.Generic;
using Arc.Api.Event.Player;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Symmetry;

internal static class MirroredBuilding
{

    [ThreadStatic] private static bool t_isWorking;

    internal static void Register()
    {
        PlayerBlockPlaceEvents.After.Register(OnPlaced);
        PlayerBlockBreakEvents.After.Register((level, player, pos, state, blockEntity) =>
            OnBroken(level, player, pos, state));
    }

    private static void OnPlaced(Level level, Player player, BlockPos pos, BlockState state)
    {
        ForEachMirror(player, pos, mirror => Repeat(level, player, mirror, pos, state));
    }

    private static void OnBroken(Level level, Player player, BlockPos pos, BlockState state)
    {
        ForEachMirror(player, pos, mirror => Remove(level, player, mirror, pos, state));
    }

    private static void ForEachMirror(Player player, BlockPos pos, Action<PlacedMirror> work)
    {
        if (t_isWorking)
            return;
        t_isWorking = true;
        try
        {
            int range = EquipmentSettings.SymmetryRange.Value;
            for (uint slot = 0; slot < Inventory.GetSelectionSize(); slot++)
            {
                ItemInstance stack = player.Inventory.GetItem(slot);
                if (!stack.IsEmpty() && stack.GetItem() == SymmetryWandItem.Wand &&
                    PlacedMirror.Of(stack) is { IsEnabled: true } mirror &&
                    mirror.Pos.DistSqr(pos) <= range * range)
                    work(mirror);
            }
        }
        finally
        {
            t_isWorking = false;
        }
    }

    private static void Repeat(Level level, Player player, PlacedMirror mirror, BlockPos pos, BlockState state)
    {
        var stock = new PlacingStock(player, state.GetBlock());
        var targets = new List<BlockPos> { pos };
        MirrorAlignment alignment = mirror.Alignment;
        for (int image = 0; image < alignment.ImageCount; image++)
        {
            BlockPos target = alignment.Reflect(image, mirror.Pos, pos);
            BlockState reflected = alignment.Reflect(image, state);
            if (targets.Contains(target) || !IsFree(level, target, reflected) ||
                !player.IsCreative() && !(IsReplaceable(level, target) && stock.TryTake()))
                continue;
            level.SetBlockAndUpdate(target, reflected);
            targets.Add(target);
        }

        SymmetryChannel.ShowEffect(player, mirror.Pos, targets);
    }

    private static bool IsFree(Level level, BlockPos pos, BlockState state)
    {
        AABB shape = state.GetClipAABB(level, pos);
        return state.GetBlock().CanSurvive(level, pos, state) &&
               (shape == null || level.IsUnobstructed(shape.Move(pos)));
    }

    private static bool IsReplaceable(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetMaterial().IsReplaceable() && !state.GetBlock().IsIndestructible();
    }

    private static void Remove(Level level, Player player, PlacedMirror mirror, BlockPos pos, BlockState broken)
    {
        var targets = new List<BlockPos> { pos };
        MirrorAlignment alignment = mirror.Alignment;
        for (int image = 0; image < alignment.ImageCount; image++)
        {
            BlockPos target = alignment.Reflect(image, mirror.Pos, pos);
            BlockState state = level.GetBlockState(target);
            Block block = state.GetBlock();
            if (targets.Contains(target) || block == Blocks.Air ||
                !player.IsCreative() && block != broken.GetBlock())
                continue;
            targets.Add(target);
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, target, Block.GetStateId(state));
            BlockEntity blockEntity = level.GetBlockEntity(target);
            level.RemoveBlock(target);
            if (!player.IsCreative())
                Harvest(level, player, pos, target, state, blockEntity);
        }

        SymmetryChannel.ShowEffect(player, mirror.Pos, targets);
    }

    private static void Harvest(Level level, Player player, BlockPos dropPos, BlockPos pos, BlockState state,
        BlockEntity blockEntity)
    {
        ItemInstance tool = player.GetMainHandItem();
        ItemInstance used = tool.IsEmpty() ? tool : tool.Copy();
        if (!tool.IsEmpty())
            tool.MineBlock(level, state, pos, player);
        state.GetBlock().PlayerDestroy(level, player, dropPos, state, blockEntity, used);
    }
}
