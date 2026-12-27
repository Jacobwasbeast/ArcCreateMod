using System;
using Arc.Api.Client.Rendering;
using ArcCreate.ChainConveyors;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class ChainOutlines
{
    private const int Aimed = 0x000000;
    private const int AimedAlpha = 102;
    private const int Selected = 0xFFFFFF;
    private const int Fitting = 0x95CD41;
    private const int Failing = 0xEA5C2B;
    private const int Solid = 255;
    private const float ThinWidth = 1.0f / 64.0f;
    private const float Width = 1.0f / 16.0f;
    private const float PointSize = 1.0f / 6.0f;
    private const int Corners = 8;
    private const float CornerAngle = 45.0f;
    private const double WheelRadius = 1.25;
    private const double WheelBottom = 0.125;
    private const double WheelTop = 0.875;
    private const double StrandReach = 0.875;
    private const double StrandInset = 0.5;

    internal static void Register()
    {
        WorldRenderEvents.BlockOutline.Register((context, hit) =>
            context.CameraEntity is not MultiplayerLocalPlayer player || ChainHands.Of(player).Aim.Conveyor == null);
        WorldRenderEvents.AfterTranslucent.Register(Draw);
    }

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not MultiplayerLocalPlayer player)
            return;
        ChainHands hands = ChainHands.Of(player);
        if (hands.Aim.Conveyor is { } conveyor && (hands.Selection.Second == null || hands.Aim.Link != null))
            DrawAimed(context, conveyor.Pos, hands.Aim.Link);
        if (hands.ShowsPoint(player) &&
            hands.Aim.Conveyor.Boxes.FindPoint(hands.Aim.Position, hands.Aim.Link?.Offset) is { } point)
            DrawPoint(context, point);
        if (hands.Selection.First is { } first)
            DrawSelection(context, first, hands.Selection);
    }

    private static void DrawAimed(WorldRenderContext context, BlockPos conveyor, ChainLink link)
    {
        BufferBuilder buffer = Beams.Begin(context, Aimed, AimedAlpha);
        if (link == null)
            AddWheel(buffer, conveyor, ThinWidth);
        else
            AddLink(buffer, link);
        Beams.End();
    }

    private static void DrawPoint(WorldRenderContext context, Vector3d point)
    {
        BufferBuilder buffer = Beams.Begin(context, Selected, Solid);
        Beams.AddPoint(buffer, point, PointSize);
        Beams.End();
    }

    private static void DrawSelection(WorldRenderContext context, BlockPos first, ChainSelection selection)
    {
        int color = selection.Second == null ? Selected : selection.Fits ? Fitting : Failing;
        BufferBuilder buffer = Beams.Begin(context, color, Solid);
        AddWheel(buffer, first, Width);
        if (selection.Second is { } second)
        {
            AddWheel(buffer, second, Width);
            AddStrands(buffer, first, second);
        }

        Beams.End();
    }

    private static void AddWheel(BufferBuilder buffer, BlockPos conveyor, float width)
    {
        for (int corner = 0; corner < Corners; corner++)
        {
            float from = (corner - 0.5f) * CornerAngle;
            float to = from + CornerAngle;
            AddRim(buffer, conveyor, from, to, WheelBottom, width);
            AddRim(buffer, conveyor, from, to, WheelTop, width);
        }
    }

    private static void AddRim(BufferBuilder buffer, BlockPos conveyor, float from, float to, double height,
        float width)
    {
        Beams.Add(buffer, LoopAngle.GetPoint(conveyor, from, WheelRadius, height),
            LoopAngle.GetPoint(conveyor, to, WheelRadius, height), width);
    }

    private static void AddStrands(BufferBuilder buffer, BlockPos first, BlockPos second)
    {
        double x = second.X - first.X;
        double y = second.Y - first.Y;
        double z = second.Z - first.Z;
        double level = Math.Sqrt(x * x + z * z);
        double length = Math.Sqrt(level * level + y * y);
        if (level == 0.0)
            return;
        double inset = StrandInset / length;
        for (int side = -1; side <= 1; side += 2)
        {
            double startX = first.X + 0.5 - z / level * StrandReach * side;
            double startY = first.Y + 0.5;
            double startZ = first.Z + 0.5 + x / level * StrandReach * side;
            Beams.Add(buffer, Vec3.NewTemp(startX + x * inset, startY + y * inset, startZ + z * inset),
                Vec3.NewTemp(startX + x * (1.0 - inset), startY + y * (1.0 - inset), startZ + z * (1.0 - inset)),
                Width);
        }
    }

    private static void AddLink(BufferBuilder buffer, ChainLink link)
    {
        for (int corner = 0; corner < 4; corner++)
        {
            int side = (corner & 1) * 2 - 1;
            int up = (corner >> 1) * 2 - 1;
            Beams.Add(buffer, link.GetCorner(0.0, side * ChainLink.Thickness, up * ChainLink.Thickness),
                link.GetCorner(link.Length, side * ChainLink.Thickness, up * ChainLink.Thickness), ThinWidth);
        }

        for (int end = 0; end < 2; end++)
        for (int half = -1; half <= 1; half += 2)
        {
            double along = end * link.Length;
            Beams.Add(buffer, link.GetCorner(along, half * ChainLink.Thickness, -ChainLink.Thickness),
                link.GetCorner(along, half * ChainLink.Thickness, ChainLink.Thickness), ThinWidth);
            Beams.Add(buffer, link.GetCorner(along, -ChainLink.Thickness, half * ChainLink.Thickness),
                link.GetCorner(along, ChainLink.Thickness, half * ChainLink.Thickness), ThinWidth);
        }
    }
}
