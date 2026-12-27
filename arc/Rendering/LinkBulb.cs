using System;
using Arc.Api.Client.Models;
using ArcCreate.Redstone.Links;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal static class LinkBulb
{
    private const float LeastGlow = 0.125f;
    private const float GlowCentre = 0.75f;
    private const float Brightest = 200.0f / 255.0f;
    private const float FullBright = 240.0f;
    private const float RightAngle = 90.0f;
    private const float Middle = 0.5f;
    private const float Pixel = 1.0f / 16.0f;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const int One = 1;

    private static readonly SpinningPart s_tube = new("block/display_link/tube", Direction.UP);
    private static readonly SpinningPart s_glow = new("block/display_link/glow", Direction.UP);

    internal static void Load(ModelLoadingContext context)
    {
        s_tube.Request(context);
        s_glow.Request(context);
    }

    internal static void Draw(BlockEntity link, LinkGlow light, Direction outward, Vec3 bulb, float partialTicks)
    {
        float glow = light.Get(partialTicks);
        if (glow < LeastGlow)
            return;
        bool isUpright = outward.Axis == DirectionAxis.Y;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(Middle, Middle, Middle);
        GlStateManager.Rotatef(2.0f * RightAngle - (isUpright ? 0.0f : outward.ToYRot()), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(isUpright ? outward == Direction.UP ? 0.0f : 2.0f * RightAngle : -RightAngle, 1.0f, 0.0f,
            0.0f);
        GlStateManager.Translatef((float)bulb.X * Pixel, (float)bulb.Y * Pixel, (float)bulb.Z * Pixel);
        GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        GlStateManager.DisableLighting();
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        s_tube.DrawHere(Direction.UP);
        float strength = Math.Clamp(1.0f - 2.0f * (glow - GlowCentre) * (glow - GlowCentre), 0.0f, 1.0f) * Brightest;
        GlStateManager.BlendFunc(One, One);
        GlStateManager.Color4f(strength, strength, strength, 1.0f);
        s_glow.DrawHere(Direction.UP);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
        BlockLight.Use(link.Level, link.Pos);
        GlStateManager.PopMatrix();
    }
}
