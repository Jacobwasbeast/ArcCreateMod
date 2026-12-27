using System;
using ArcCreate.Burners;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class BurnerRenderer : BlockEntityRenderer
{
    private const float FullBright = 240.0f;
    private const float LiftScale = 0.175f;
    private const float LiftedAbove = 0.125f;
    private const float HeadDrop = 0.75f;
    private const float SmallRodsRise = 1.0f / 8.0f;
    private const float LargeRodsDrop = 3.0f / 16.0f;
    private const double BobTicks = 16.0;
    private const int BobSteps = 13;
    private const float HotBob = 1.0f / 64.0f;
    private const float ColdBob = 1.0f / 16.0f;
    private const double FlameSpeed = 1.0 / 32.0;
    private const double FlameSpeedPerHeat = 1.0 / 64.0;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var burner = (BurnerBlockEntity)blockEntity;
        HeatLevel heat = burner.Heat;
        if (breakProgress >= 0 || heat == HeatLevel.None)
            return;
        BindTexture(Textures.BlocksLocation);
        Draw(heat, burner.Head, burner.Pos, (float)x, (float)y, (float)z, a);
    }

    internal static void Draw(HeatLevel heat, BurnerHead head, BlockPos pos, float left, float bottom, float front,
        float partialTicks)
    {
        GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        float lift = head.GetLift(partialTicks) * LiftScale;
        float angle = head.GetAngle(partialTicks);
        double time = RotationClock.GetTime(partialTicks);
        double bob = time / BobTicks + (pos.GetHashCode() & int.MaxValue) % BobSteps;
        bool isHot = heat.IsAtLeast(HeatLevel.Fading);
        float bobHeight = isHot ? HotBob : ColdBob;
        BurnerParts.Blaze(heat, lift > LiftedAbove).Draw(left, bottom + Bob(bob, bobHeight) - lift * HeadDrop, front,
            Direction.UP, DirectionAxis.Y, angle);
        if (!isHot)
            return;
        BurnerParts.SmallRods(heat).Draw(left, bottom + Bob(bob + Math.PI, bobHeight) + lift + SmallRodsRise, front,
            Direction.UP, DirectionAxis.Y, 0.0f);
        BurnerParts.LargeRods(heat).Draw(left, bottom + Bob(bob + Math.PI / 2.0, bobHeight) + lift - LargeRodsDrop,
            front, Direction.UP, DirectionAxis.Y, 0.0f);
        if (lift > LiftedAbove)
            DrawFlame(heat, left, bottom, front, angle, time * (FlameSpeed + FlameSpeedPerHeat * heat.Index));
    }

    private static void DrawFlame(HeatLevel heat, float x, float y, float z, float angle, double scroll)
    {
        BurnerParts.FlameTexture(heat).Bind();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(angle, 0.0f, 1.0f, 0.0f);
        BurnerParts.Flame.Draw(HalfScroll(scroll / 2.0), HalfScroll(scroll));
        GlStateManager.PopMatrix();
    }

    private static float Bob(double phase, float height) => (float)Math.Sin(phase) * height;

    private static float HalfScroll(double scroll) => (float)(scroll - Math.Floor(scroll)) / 2.0f;
}
