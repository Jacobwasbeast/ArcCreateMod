using System;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Stock.Gauges;

internal static class GaugeLight
{
    private const float LeastGlow = 0.125f;
    private const float GlowCentre = 0.75f;
    private const float Brightest = 200.0f / 255.0f;
    private const float FullBright = 240.0f;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const int One = 1;

    internal static void Draw(GaugePanel panel, float partialTicks)
    {
        SpinningPart bulb = panel.IsPaused || panel.LacksAddress ? GaugeParts.RedBulb : GaugeParts.Bulb;
        float glow = panel.Bulb.Get(partialTicks);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        if (glow < LeastGlow)
        {
            bulb.DrawHere(Direction.UP);
            GlStateManager.DisableBlend();
            return;
        }

        GlStateManager.DisableLighting();
        GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        bulb.DrawHere(Direction.UP);
        float strength = Math.Clamp(1.0f - 2.0f * (glow - GlowCentre) * (glow - GlowCentre), 0.0f, 1.0f) * Brightest;
        GlStateManager.BlendFunc(One, One);
        GlStateManager.Color4f(strength, strength, strength, 1.0f);
        bulb.DrawHere(Direction.UP);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
        BlockLight.Use(panel.Level, panel.Gauge.Pos);
    }
}
