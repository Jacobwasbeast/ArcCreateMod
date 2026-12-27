using System;
using Arc.Api.Client.Models;
using ArcCreate.Redstone.DisplayLinks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class DisplayLinkRenderer : BlockEntityRenderer
{
    private const float LeastGlow = 0.125f;
    private const float GlowCentre = 0.75f;
    private const float Brightest = 200.0f / 255.0f;
    private const float FullBright = 240.0f;
    private const float RightAngle = 90.0f;
    private const float Near = 5.0f / 16.0f;
    private const float Far = 11.0f / 16.0f;
    private const float Height = 7.0f / 16.0f;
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

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var link = (DisplayLinkBlockEntity)blockEntity;
        BlockState state = link.Level.GetBlockState(link.Pos);
        float glow = link.GetGlow(a);
        if (breakProgress >= 0 || state.GetBlock() is not DisplayLinkBlock || glow < LeastGlow)
            return;
        Direction facing = DisplayLinkBlock.FacingOf(state);
        bool isUpright = facing.Axis == DirectionAxis.Y;
        BindTexture(Textures.BlocksLocation);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef(2.0f * RightAngle - (isUpright ? 0.0f : facing.ToYRot()), 0.0f, 1.0f, 0.0f);
        GlStateManager.Rotatef(isUpright ? facing == Direction.UP ? 0.0f : 2.0f * RightAngle : -RightAngle, 1.0f, 0.0f,
            0.0f);
        GlStateManager.Translatef(isUpright ? Near : Far, Height, isUpright ? Far : Near);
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
