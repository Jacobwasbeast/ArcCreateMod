using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Rendering.Outlines;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Placement;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal static class TrackOutlines
{
    private const int Aimed = 0x000000;
    private const int Startable = 0xFFFFFF;
    private const int Unstartable = 0xFF4020;
    private const int AimedAlpha = 102;
    private const int Solid = 255;
    private const float ThinWidth = 1.0f / 64.0f;
    private const float RunWidth = 1.0f / 8.0f;
    private const float CurveWidth = 1.0f / 16.0f;
    private const double RailReach = 15.0 / 16.0;
    private const double RailLift = 4.0 / 16.0;
    private const double Overhang = 1.0 / 8.0;
    private const double SmallestShare = 1.0 / 8.0;
    private const int FittingColor = 0x95CD41;
    private const int FailingColor = 0xEA5C2B;
    private const int ChannelMask = 0xFF;
    private const int ChannelBits = 8;
    private const float PreviewScale = 17.0f / 16.0f;

    private static readonly StandaloneTexture s_checkers =
        new("special/thin_checkerboard");

    internal static void Register()
    {
        WorldRenderEvents.BlockOutline.Register((context, hit) =>
            context.CameraEntity is not LocalPlayer player || !DrawAimedBlock(context, player, hit));
        WorldRenderEvents.AfterEntities.Register(Draw);
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer { UserIndex: >= 0 } player)
            return;
        if (TrackAim.Of(player).Curve is { } hit)
        {
            BufferBuilder buffer = Beams.Begin(context, FindCurveColor(player), AimedAlpha);
            AddBox(buffer, hit.Box, Vector3d.Zero);
            Beams.End();
        }

        SignalSections.Draw(context, player);
        DrawTarget(context, player);
        TrackPreview preview = TrackPreview.Of(player);
        if (preview.Plan == null)
            return;
        DrawHints(context, preview.Fitting, FittingColor);
        DrawHints(context, preview.Failing, FailingColor);
        DrawPlan(context, preview.Plan, preview.Fit);
    }

    private static int FindCurveColor(LocalPlayer player)
    {
        if (player.GetMainHandItem().GetItem() is TargetItem)
            return TargetPreview.Of(player).Shown == null ? Unstartable : Startable;
        return TrackItem.IsHeldBy(player) ? Unstartable : Aimed;
    }

    private static void DrawTarget(WorldRenderContext context, LocalPlayer player)
    {
        TargetPreview preview = TargetPreview.Of(player);
        if (preview.Shown is not { } pick)
            return;
        Vector3d offset = Vector3d.CornerOf(pick.Pos) - Beams.FindCamera(context);
        SpinningPart part = TrackParts.FindMarker(preview.Kind);
        Lighting.TurnOn();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
        TrackMarker.Draw(part, player.Level, pick, (float)offset.X, (float)offset.Y, (float)offset.Z, PreviewScale);
    }

    private static bool DrawAimedBlock(WorldRenderContext context, LocalPlayer player, HitResult hit)
    {
        if (hit is not { Type: HitResultType.Block })
            return false;
        BlockPos pos = hit.AsBlockPos;
        BlockState state = player.Level.GetBlockState(pos);
        if (state.GetBlock() is not IWideBlock block)
            return false;
        int color = Aimed;
        if (TrackItem.IsHeldBy(player) && TrackBlock.Is(state))
            color = TrackItem.FindStartProblem(player.Level, pos, state) == null ? Startable : Unstartable;
        BufferBuilder buffer = Beams.Begin(context, color, AimedAlpha);
        foreach (TiltedBox box in block.GetWideBoxes(state))
            AddBox(buffer, box, Vector3d.CornerOf(pos));
        Beams.End();
        return true;
    }

    private static void DrawHints(WorldRenderContext context, HashSet<BlockPos> cells, int color)
    {
        if (cells is not { Count: > 0 })
            return;
        foreach (BlockPos cell in cells)
        {
            new ClusterOutline(cells, cell).Draw(context, color, 0.0f, s_checkers);
            return;
        }
    }

    private static void DrawPlan(WorldRenderContext context, TrackPlan plan, float fit)
    {
        BufferBuilder buffer = Beams.Begin(context, Mix(fit), Solid);
        int hidden = plan.Curve == null && plan.First.Extent > 0 ? 2 : 0;
        AddRun(buffer, plan.First, plan.First.Extent - hidden);
        AddRun(buffer, plan.Second, plan.Second.Extent);
        if (plan.Curve != null)
            AddCurve(buffer, plan.Curve.Shape, fit);
        Beams.End();
    }

    private static void AddRun(BufferBuilder buffer, TrackRun run, int length)
    {
        Vector3d across = run.Normal.Cross(run.Along) * RailReach;
        Vector3d from = run.End - run.Along * Overhang + new Vector3d(0.0, RailLift, 0.0);
        Vector3d to = run.End + run.Axis * length + new Vector3d(0.0, RailLift, 0.0);
        Add(buffer, from + across, to + across, RunWidth);
        Add(buffer, from - across, to - across, RunWidth);
    }

    private static void AddCurve(BufferBuilder buffer, CurveShape shape, float fit)
    {
        double share = SmallestShare + (1.0 - SmallestShare) * fit;
        float width = CurveWidth * (1.0f + fit);
        CurvePoint previous = shape.GetPoint(0.0);
        for (int i = 1; i <= shape.Segments; i++)
        {
            CurvePoint point = shape.GetPoint(i / (double)shape.Segments);
            for (int side = -1; side <= 1; side += 2)
            {
                Vector3d from = GetRail(previous, side);
                Vector3d to = GetRail(point, side);
                Vector3d middle = (from + to) * 0.5;
                Add(buffer, middle + (from - middle) * share, middle + (to - middle) * share, width);
            }

            previous = point;
        }
    }

    private static Vector3d GetRail(CurvePoint point, int side)
    {
        return point.Position + point.Across * (RailReach * side) + new Vector3d(0.0, RailLift, 0.0);
    }

    private static void AddBox(BufferBuilder buffer, TiltedBox box, Vector3d origin)
    {
        for (int corner = 0; corner < 8; corner++)
        for (int bit = 1; bit < 8; bit <<= 1)
            if ((corner & bit) == 0)
                Add(buffer, origin + box.GetCorner(corner), origin + box.GetCorner(corner | bit), ThinWidth);
    }

    private static void Add(BufferBuilder buffer, Vector3d from, Vector3d to, float width)
    {
        Beams.Add(buffer, Vec3.NewTemp(from.X, from.Y, from.Z), Vec3.NewTemp(to.X, to.Y, to.Z), width);
    }

    private static int Mix(float fit)
    {
        int color = 0;
        for (int shift = 0; shift <= 2 * ChannelBits; shift += ChannelBits)
        {
            int from = FailingColor >> shift & ChannelMask;
            int to = FittingColor >> shift & ChannelMask;
            color |= (int)(from + (to - from) * fit) << shift;
        }

        return color;
    }
}
