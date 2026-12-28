using System;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Rendering.Contraptions.Actors;
using ArcCreate.Trains.Driving;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Trains;

internal sealed class ControlsPainter : ActorPainter
{
    private const float HalfTurn = 180.0f;
    private const float Depth = 4.0f / 16.0f;
    private const float RestAngle = 45.0f;
    private const float Lowered = -0.15f;
    private const float Raised = 0.05f;
    private const float SpeedSwing = 70.0f;
    private const float SpeedRest = 25.0f;
    private const float TurnSwing = 15.0f;
    private const float LeverDrop = -6.0f / 16.0f;
    private const float LeverBack = -3.0f / 16.0f;
    private const float LeverGap = 6.0f / 16.0f;

    internal override void Draw(ActorContext context, float partialTicks)
    {
        if (context.Scratch is not ControlLevers levers)
            return;
        BlockPos pos = context.Block.Pos;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(pos.X + 0.5f, pos.Y + 0.5f, pos.Z + 0.5f);
        GlStateManager.Rotatef(HalfTurn - TrainControlsBlock.GetFacing(context.State).ToYRot(), 0.0f, 1.0f, 0.0f);
        ControlParts.Cover.DrawHere(Direction.UP);
        float raise = levers.GetRaise(partialTicks);
        float height = Lowered + (Raised - Lowered) * raise * raise;
        DrawLever(levers.GetSpeed(partialTicks) * SpeedSwing - SpeedRest, height, 0.0f);
        DrawLever(levers.GetTurn(partialTicks) * TurnSwing, height, LeverGap);
        GlStateManager.PopMatrix();
    }

    private static void DrawLever(float angle, float height, float x)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, Depth, Depth);
        GlStateManager.Rotatef(Math.Clamp(angle, -RestAngle, RestAngle) - RestAngle, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, height, 0.0f);
        GlStateManager.Rotatef(RestAngle, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(x, LeverDrop, LeverBack);
        ControlParts.Lever.DrawHere(Direction.UP);
        GlStateManager.PopMatrix();
    }
}
