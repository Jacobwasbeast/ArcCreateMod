using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Logistics.Depots;
using ArcCreate.Rendering.Tracks;
using ArcCreate.Trains.Stations;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Trains;

internal sealed class StationRenderer : BlockEntityRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float RaisedTurn = 270.0f;
    private const float ShownHeight = 0.75f;
    private const float Nudge = 1.0f / 512.0f;
    private const float FlagHeight = 9.5f / 16.0f;
    private const float FlagNear = 2.0f / 16.0f;
    private const float FlagFar = 14.0f / 16.0f;
    private const float FlagPivot = 0.5f / 16.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var station = (StationBlockEntity)blockEntity;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        DepotRenderer.DrawItems(((IDepot)station).Items, ((float)x, (float)y, (float)z), a);
        GlStateManager.PopMatrix();
        TrackPick pick = station.Target.Pick;
        BlockState track = station.Level.GetBlockState(pick.Pos);
        if (!TrackBlock.Is(track))
            return;
        bool isAssembling = station.IsAssembling && !station.Status.IsPresent;
        BindTexture(Textures.BlocksLocation);
        BlockLight.Use(station.Level, station.GetBlockPos());
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        DrawFlag(station, FindRear(track, station.Target.IsForward), pick.Pos - station.GetBlockPos(), isAssembling, a);
        GlStateManager.PopMatrix();
        BlockPos offset = pick.Pos - station.GetBlockPos();
        if (isAssembling)
            DrawArea(station, (float)x + offset.X, (float)y + offset.Y, (float)z + offset.Z);
        else
            TrackMarker.Draw(TrackParts.StationMarker, station.Level, pick, (float)x + offset.X, (float)y + offset.Y,
                (float)z + offset.Z);
        BlockLight.Use(station.Level, station.GetBlockPos());
    }

    private static Direction FindRear(BlockState track, bool isForward)
    {
        IReadOnlyList<Vector3d> axes = TrackBlock.ShapeOf(track).Axes;
        Vector3d axis = axes[axes.Count - 1] * (isForward ? 1.0 : -1.0);
        return new Vector3d(axis.X, 0.0, axis.Z).GetNearest();
    }

    private static void DrawFlag(StationBlockEntity station, Direction rear, BlockPos toTrack, bool isAssembling,
        float partialTicks)
    {
        Direction beside = rear.GetClockWise();
        bool isFlipped = toTrack.X * beside.StepX + toTrack.Z * beside.StepZ > 0;
        float side = isFlipped ? 1.0f : -1.0f;
        float height = station.Flag.GetHeight(partialTicks);
        SpinningPart flag = isAssembling ? TrackParts.AssemblyFlag :
            height > ShownHeight ? TrackParts.RaisedFlag : TrackParts.LoweredFlag;
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        GlStateManager.Rotatef(-rear.ToYRot() - QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(Nudge, FlagHeight, isFlipped ? FlagFar - Nudge : FlagNear + Nudge);
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        GlStateManager.Rotatef(side * (GetProgress(station.Flag, height) * QuarterTurn + RaisedTurn), 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(FlagPivot, 0.0f, 0.0f);
        GlStateManager.Rotatef(isFlipped ? 0.0f : HalfTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-FlagPivot, 0.0f, 0.0f);
        flag.DrawCentred();
    }

    private static float GetProgress(StationFlag flag, float height)
    {
        float progress = MathF.Pow(Math.Min(height * 5.0f, 1.0f), 2.0f);
        if (!flag.IsRising || progress < 1.0f)
            return progress;
        float wiggle = (height - 0.2f) / 0.8f;
        return progress + MathF.Sin(wiggle * 2.0f * MathF.PI * 4.0f) / 8.0f / Math.Max(1.0f, 8.0f * wiggle);
    }

    private static void DrawArea(StationBlockEntity station, float x, float y, float z)
    {
        if (station.FindArea() is not { } area)
            return;
        float turn = area.Rear.ToYRot();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(area.Rear.Axis == DirectionAxis.X ? -turn : turn, 0.0f, 1.0f, 0.0f);
        int bogey = 0;
        for (int i = 0; i < area.Length; i++)
        {
            GlStateManager.Translatef(0.0f, 0.0f, 1.0f);
            bool isBogey = bogey < area.Bogeys.Count && area.Bogeys[bogey] == i;
            if (isBogey)
                bogey++;
            else if (!area.Accepts(i))
                continue;
            if (isBogey)
                GlStateManager.Color4f(0xCA / 255.0f, 1.0f, 0x96 / 255.0f, 1.0f);
            else
                GlStateManager.Color4f(0x96 / 255.0f, 0xB5 / 255.0f, 1.0f, 1.0f);
            BlockLight.Use(station.Level, area.GetTrack(i));
            TrackParts.AssemblyMarker.DrawHere(Direction.UP);
        }
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PopMatrix();
    }
}
