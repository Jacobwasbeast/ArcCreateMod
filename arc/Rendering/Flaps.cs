using System;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class Flaps
{
    private const int Count = 4;
    private const float StartOffset = 0.075f / 16.0f;
    private const float Step = -3.05f / 16.0f;
    private const float PivotHeight = 2.0f / 16.0f;
    private const float MostSwing = 30.0f;
    private const float LastIntensity = 1.5f;
    private const float InwardSwing = 0.5f;
    private const float QuarterTurn = 90.0f;

    internal static void Draw(SpinningPart flap, float x, float y, float z, Direction facing, float swing,
        float offset, float pivot)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(-QuarterTurn * facing.Data2D + 2.0f * QuarterTurn, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(StartOffset, PivotHeight, pivot - 0.5f - offset);
        for (int i = 0; i < Count; i++)
        {
            GlStateManager.PushMatrix();
            GlStateManager.Rotatef(GetAngle(swing, i), 1.0f, 0.0f, 0.0f);
            flap.Draw(-0.5f, -0.5f - PivotHeight, -pivot, Direction.North, DirectionAxis.Y, 0.0f);
            GlStateManager.PopMatrix();
            GlStateManager.Translatef(Step, 0.0f, 0.0f);
        }

        GlStateManager.PopMatrix();
    }

    private static float GetAngle(float swing, int index)
    {
        float intensity = index == Count - 1 ? LastIntensity : index + 1;
        float angle = MathF.Sin((1.0f - Math.Abs(swing)) * MathF.PI * intensity) * MostSwing * swing;
        return swing < 0.0f ? angle * InwardSwing : angle;
    }
}
