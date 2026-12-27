using System;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Trains;

internal static class BogeyPainter
{
    private const float Drop = -1.5f - 1.0f / 128.0f;
    private const float ShaftHeight = 0.75f;
    private const float SmallWheelHeight = 12.0f / 16.0f;
    private const float Shrink = 1.0f - 1.0f / 512.0f;
    private const float BeltRadius = 5.0f / 16.0f;
    private const float PinReach = 0.25f;
    private const float RadiansPerDegree = MathF.PI / 180.0f;

    internal static void Draw(bool isLarge, float angle)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, Drop, 0.0f);
        DrawShaft(0.5f, angle, Direction.South);
        DrawShaft(-0.5f, angle, Direction.South);
        if (isLarge)
            DrawLarge(angle);
        else
            DrawSmall(angle);
        GlStateManager.PopMatrix();
    }

    private static void DrawSmall(float angle)
    {
        DrawShrunk(BogeyParts.Frame);
        DrawWheels(BogeyParts.SmallWheels, SmallWheelHeight, 1.0f, angle);
        DrawWheels(BogeyParts.SmallWheels, SmallWheelHeight, -1.0f, angle);
    }

    private static void DrawLarge(float angle)
    {
        DrawShaft(1.0f, angle, Direction.East);
        DrawShaft(-1.0f, angle, Direction.East);
        DrawShrunk(BogeyParts.Drive);
        DrawBelt(angle);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 0.0f, PinReach * MathF.Sin(angle * RadiansPerDegree));
        BogeyParts.Piston.DrawCentred();
        GlStateManager.PopMatrix();
        DrawWheels(BogeyParts.LargeWheels, 1.0f, 0.0f, angle);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(angle, 1.0f, 0.0f, 0.0f);
        GlStateManager.Translatef(0.0f, PinReach, 0.0f);
        GlStateManager.Rotatef(-angle, 1.0f, 0.0f, 0.0f);
        BogeyParts.Pin.DrawCentred();
        GlStateManager.PopMatrix();
    }

    private static void DrawShaft(float z, float angle, Direction along)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, ShaftHeight, z);
        GlStateManager.Rotatef(angle, along.StepX, 0.0f, along.StepZ);
        SpinningParts.Shaft.DrawHere(along);
        GlStateManager.PopMatrix();
    }

    private static void DrawShrunk(SpinningPart part)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(Shrink, Shrink, Shrink);
        part.DrawCentred();
        GlStateManager.PopMatrix();
    }

    private static void DrawWheels(SpinningPart wheels, float y, float z, float angle)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, y, z);
        GlStateManager.Rotatef(angle, 1.0f, 0.0f, 0.0f);
        wheels.DrawCentred();
        GlStateManager.PopMatrix();
    }

    private static void DrawBelt(float angle)
    {
        float scroll = BeltRadius * RadiansPerDegree * angle;
        BogeyParts.BeltTexture.Bind();
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(Shrink, Shrink, Shrink);
        GlStateManager.Translatef(0.5f, 0.5f, 0.5f);
        BogeyParts.Belt.Draw(0.0f, (scroll - MathF.Floor(scroll)) / 2.0f);
        GlStateManager.PopMatrix();
        Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
    }
}
