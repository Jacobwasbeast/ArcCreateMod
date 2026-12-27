using System;
using ArcCreate.Arms;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class ArmRenderer : KineticRenderer
{
    private const float QuarterTurn = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float LowerOffset = 135.0f;
    private const float HeadOffset = 45.0f;
    private const float BaseHeight = 4.0f / 16.0f;
    private const float LowerHeight = 2.0f / 16.0f;
    private const float LowerLength = 14.0f / 16.0f;
    private const float UpperLength = 15.0f / 16.0f;
    private const float GripDepth = 6.0f / 16.0f;
    private const float EmptyGrip = 1.0f / 16.0f;
    private const float SolidGrip = 3.0f / 16.0f;
    private const float FlatGrip = 5.0f / 64.0f;
    private const float SolidScale = 0.5f;
    private const float FlatScale = 0.625f;
    private const float SolidDepth = 9.0f / 16.0f;
    private const float FlatDepth = 10.0f / 16.0f;
    private const int DancePhases = 64;
    private const float DanceTurn = 10.0f;
    private const float DanceLowest = -45.0f;
    private const float DanceLowerSwing = 30.0f;
    private const float DanceUpperSwing = 70.0f;

    protected override void Draw(KineticBlockEntity entity, BlockState state, KineticBlock block, float x, float y,
        float z, float partialTicks)
    {
        var arm = (ArmBlockEntity)entity;
        MachineParts.ArmCog.Draw(x, y, z, Direction.UP, DirectionAxis.Y,
            Turned(arm.Speed, partialTicks) + GetOffset(DirectionAxis.Y, arm.Pos));
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        if (ArmBlock.IsOnCeiling(state))
            GlStateManager.Rotatef(HalfTurn, 1.0f, 0.0f, 0.0f);
        if (arm.Phase == ArmPhase.Dancing && arm.Speed != 0.0f)
        {
            DrawDancing(arm, partialTicks);
        }
        else
        {
            ArmPose pose = arm.GetPose(partialTicks);
            DrawArm(arm.Held, pose.Base, pose.Lower - LowerOffset, pose.Upper - QuarterTurn, pose.Head,
                Rainbow.White);
        }

        GlStateManager.PopMatrix();
    }

    private static void DrawDancing(ArmBlockEntity arm, float partialTicks)
    {
        double time = RotationClock.GetTime(partialTicks) +
                      (AxisMath.AcrossSum(DirectionAxis.Y, arm.Pos) + arm.Pos.Y) % DancePhases;
        float lower = DanceLowest + DanceLowerSwing * (float)(Math.Sin(time / 4.0) + 1.0);
        float upper = DanceLowest + DanceUpperSwing * (float)(Math.Sin(time / 8.0) + 1.0) / 2.0f;
        DrawArm(arm.Held, (float)(time * DanceTurn % (HalfTurn * 2.0f)), lower, upper, -lower,
            Rainbow.GetColor(RotationClock.GetTime(0.0f)));
    }

    private static void DrawArm(ItemInstance held, float turn, float lower, float upper, float head, int color)
    {
        GlStateManager.Translatef(0.0f, BaseHeight, 0.0f);
        GlStateManager.Rotatef(turn, 0.0f, 1.0f, 0.0f);
        MachineParts.ArmBase.DrawCentred();
        Rainbow.Apply(color);
        GlStateManager.Translatef(0.0f, LowerHeight, 0.0f);
        GlStateManager.Rotatef(lower + LowerOffset, 1.0f, 0.0f, 0.0f);
        MachineParts.ArmLowerBody.DrawCentred();
        GlStateManager.Translatef(0.0f, 0.0f, -LowerLength);
        GlStateManager.Rotatef(upper - QuarterTurn, 1.0f, 0.0f, 0.0f);
        MachineParts.ArmUpperBody.DrawCentred();
        Rainbow.Apply(Rainbow.White);
        GlStateManager.Translatef(0.0f, 0.0f, -UpperLength);
        GlStateManager.Rotatef(head - HeadOffset, 1.0f, 0.0f, 0.0f);
        MachineParts.ArmClaw.DrawCentred();
        bool isSolid = !held.IsEmpty() && BeltItemPainter.IsSolid(held);
        float grip = held.IsEmpty() ? EmptyGrip : isSolid ? SolidGrip : FlatGrip;
        DrawGrip(MachineParts.ArmLowerGrip, -grip);
        DrawGrip(MachineParts.ArmUpperGrip, grip);
        if (!held.IsEmpty())
            DrawItem(held, isSolid);
    }

    private static void DrawGrip(SpinningPart part, float height)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, height, -GripDepth);
        part.DrawCentred();
        GlStateManager.PopMatrix();
    }

    private static void DrawItem(ItemInstance held, bool isSolid)
    {
        float scale = isSolid ? SolidScale : FlatScale;
        GlStateManager.Rotatef(QuarterTurn, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, isSolid ? -SolidDepth : -FlatDepth, 0.0f);
        GlStateManager.Scalef(scale, scale, scale);
        Minecraft.GetInstance().ItemRenderer.RenderStatic(held, null, TransformType.Fixed, 1.0f, false, null);
    }
}
