using System;
using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using Arc.Api.Event.Player;
using ArcCreate.Arms;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering;

internal static class ArmOutlines
{
    private const float PointWidth = 1.0f / 16.0f;

    private static readonly List<AABB> s_boxes = new();

    internal static void Register()
    {
        ArmSelection.Register();
        UseBlockCallback.Event.Register(Select);
        AttackBlockCallback.Event.Register(Deselect);
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    private static InteractionResult Select(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        if (player is not LocalPlayer local || hand != InteractionHand.MainHand || !ArmItem.IsHeldBy(player) ||
            player.IsSpectator() || ArmPointTypes.FindClicked(level, hit.AsBlockPos, hit.Direction) is not { } pos)
            return InteractionResult.Pass;
        ArmSelection.Of(local.UserIndex).Click(player, pos, local.UserIndex);
        return InteractionResult.Success;
    }

    private static InteractionResult Deselect(Player player, Level level, InteractionHand hand, BlockPos pos,
        Direction direction)
    {
        if (player is not LocalPlayer local || !ArmItem.IsHeldBy(player) ||
            ArmPointTypes.FindClicked(level, pos, direction) is not { } point)
            return InteractionResult.Pass;
        ArmSelection.Of(local.UserIndex).Remove(point);
        return InteractionResult.Fail;
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer player)
            return;
        HitResult hit = Minecraft.GetInstance().HitResult;
        ArmSelection selection = ArmSelection.Of(player.UserIndex);
        if (selection.Follow(player, hit))
            foreach (ArmPoint point in selection.Points)
                DrawPoint(context, point);
    }

    private static void DrawPoint(WorldRenderContext context, ArmPoint point)
    {
        BlockState state = point.Level.GetBlockState(point.Pos);
        s_boxes.Clear();
        state.GetBlock().GetOutlineAABBs(state, point.Level, point.Pos, s_boxes);
        if (s_boxes.Count == 0)
            return;
        AABB bounds = s_boxes[0];
        foreach (AABB box in s_boxes)
            bounds = AABB.NewTemp(Math.Min(bounds.MinX, box.MinX), Math.Min(bounds.MinY, box.MinY),
                Math.Min(bounds.MinZ, box.MinZ), Math.Max(bounds.MaxX, box.MaxX), Math.Max(bounds.MaxY, box.MaxY),
                Math.Max(bounds.MaxZ, box.MaxZ));
        BoxOutline.Draw(context, bounds, point.Color, PointWidth);
    }
}
