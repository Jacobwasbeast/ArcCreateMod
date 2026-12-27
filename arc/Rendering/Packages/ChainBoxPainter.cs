using System;
using ArcCreate.ChainConveyors;
using ArcCreate.ChainConveyors.Packages;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Packages;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Packages;

internal static class ChainBoxPainter
{
    private const float RadiansToDegrees = 180.0f / MathF.PI;
    private const float HalfTurn = 180.0f;
    private const float Lift = 10.0f / 16.0f;
    private const float HookLift = 7.0f / 16.0f;
    private const double PivotLift = 0.5;
    private const float SteepestSwing = 25.0f;

    internal static void Draw(ChainConveyorBlockEntity conveyor, float x, float y, float z, float partialTicks)
    {
        bool isLit = Draw(conveyor, conveyor.Boxes.Loop, x, y, z, partialTicks);
        foreach (ChainLane lane in conveyor.Boxes.Lanes)
            isLit |= Draw(conveyor, lane, x, y, z, partialTicks);
        if (isLit)
            BlockLight.Use(conveyor.Level, conveyor.Pos);
    }

    private static bool Draw(ChainConveyorBlockEntity conveyor, ChainLane lane, float x, float y, float z,
        float partialTicks)
    {
        bool isDrawn = false;
        foreach (ChainBox box in lane.Boxes)
        {
            if (box.Item.GetItem() is not PackageItem item || ChainBoxMotions.Find(box) is not { } motion)
                continue;
            Draw(conveyor, item, motion, x, y, z, partialTicks);
            isDrawn = true;
        }

        return isDrawn;
    }

    private static void Draw(ChainConveyorBlockEntity conveyor, PackageItem item, ChainBoxMotion motion, float x,
        float y, float z, float partialTicks)
    {
        Vector3d place = motion.GetPlace(partialTicks);
        Vector3d target = motion.GetTarget(partialTicks);
        float yaw = motion.GetYaw(partialTicks);
        Vector3d hook = target - Vector3d.CornerOf(conveyor.Pos);
        Vector3d swing = (target + new Vector3d(0.0, PivotLift, 0.0) - place).Rotate(-yaw, DirectionAxis.Y);
        BlockLight.Use(conveyor.Level, place.ToBlockPos());
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + (float)hook.X, y + (float)hook.Y + Lift, z + (float)hook.Z);
        GlStateManager.Rotatef(yaw, 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(GetSwing(-swing.X, swing.Y), 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(GetSwing(swing.Z, swing.Y), 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, HookLift - item.Style.HookOffset, 0.0f);
        PackageParts.FindBox(item)?.DrawHere(Direction.North);
        if (motion.IsFlipped)
            GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        PackageParts.FindRigging(item)?.DrawHere(Direction.North);
        GlStateManager.PopMatrix();
    }

    private static float GetSwing(double side, double up)
    {
        float angle = (float)Math.Atan2(side, up) * RadiansToDegrees / 2.0f;
        return Math.Clamp(angle, -SteepestSwing, SteepestSwing);
    }
}
