using System;
using Arc.Api.Client.Rendering;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Kinetics;
using ArcCreate.Packages.Ports;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal static class PortOutlines
{
    private const int Fitting = 0x9EDE73;
    private const int Failing = 0xFF7171;
    private const int Solid = 255;
    private const float PointSize = 1.0f / 5.0f;
    private const float LineWidth = 1.0f / 16.0f;
    private const double Inset = 0.125;
    private const int Dots = 4;
    private const float DotSpeed = 1.0f / 30.0f;
    private const float DotSize = 1.0f / 10.0f;

    internal static void Register() => WorldRenderEvents.AfterTranslucent.Register(Draw);

    private static void Draw(WorldRenderContext context)
    {
        if (context.CameraEntity is not LocalPlayer { UserIndex: >= 0 } player)
            return;
        PortSelection selection = PortSelection.Of(player);
        if (player.GetMainHandItem().GetItem() is WrenchItem)
        {
            if (Minecraft.GetInstance().HitResult is { Type: HitResultType.Block } hit &&
                player.Level.GetBlockEntity(hit.AsBlockPos) is PortBlockEntity port &&
                port.Target?.FindPoint(port) is { } target)
                Draw(context, target, port.Pos, Fitting, false);
        }
        else if (selection.Choice is { } choice && selection.FitsHand(player.GetMainHandItem()))
        {
            Draw(context, choice.Point, selection.Place, selection.Problem == null ? Fitting : Failing, true);
        }
    }

    private static void Draw(WorldRenderContext context, Vector3d point, BlockPos? port, int color, bool isPlace)
    {
        BufferBuilder buffer = Beams.Begin(context, color, Solid);
        Beams.AddPoint(buffer, point, PointSize);
        if (port is { } pos)
        {
            AddDots(buffer, PortRules.GetFoot(pos), point, context.TickDelta());
            if (isPlace)
                AddSquare(buffer, pos);
        }

        Beams.End();
    }

    private static void AddDots(BufferBuilder buffer, Vector3d from, Vector3d to, float partialTicks)
    {
        double shift = RotationClock.GetTime(partialTicks) * DotSpeed;
        shift -= Math.Floor(shift);
        for (int dot = 0; dot < Dots; dot++)
            Beams.AddPoint(buffer, from + (to - from) * ((dot + shift) / Dots), DotSize);
    }

    private static void AddSquare(BufferBuilder buffer, BlockPos pos)
    {
        for (int side = 0; side < 4; side++)
        {
            Vector3d from = GetCorner(pos, side);
            Vector3d to = GetCorner(pos, side + 1);
            Beams.Add(buffer, Vec3.NewTemp(from.X, from.Y, from.Z), Vec3.NewTemp(to.X, to.Y, to.Z), LineWidth);
        }
    }

    private static Vector3d GetCorner(BlockPos pos, int index)
    {
        index &= 3;
        return new Vector3d(pos.X + (index is 0 or 3 ? Inset : 1.0 - Inset), pos.Y,
            pos.Z + (index < 2 ? Inset : 1.0 - Inset));
    }
}
