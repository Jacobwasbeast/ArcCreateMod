using System;
using ArcCreate.Decoration.Displays;
using ArcCreate.Rendering.Tracks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;

namespace ArcCreate.Rendering;

internal sealed class NixieTubeRenderer : BlockEntityRenderer
{
    private const float FullBright = 240.0f;
    private const float RightAngle = 90.0f;
    private const float HalfTurn = 180.0f;
    private const float RadiansPerDegree = MathF.PI / HalfTurn;
    private const float TubeOffset = 4.0f / 16.0f;
    private const float Scale = 1.0f / 20.0f;
    private const float Height = 3.0f;
    private const float CeilingHeight = 5.0f;
    private const float ShadowOffset = 0.5f;
    private const float ShadowDepth = -1.0f / 16.0f;
    private const float FlickerShare = 0.25f;

    private uint _seed = 1;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        var tube = (NixieTubeBlockEntity)blockEntity;
        BlockState state = tube.Level.GetBlockState(tube.Pos);
        if (breakProgress >= 0 || state.GetBlock() is not NixieTubeBlock block)
            return;
        TubeFace face = NixieTubeBlock.FaceOf(state);
        float turn = (face == TubeFace.WallReversed ? RightAngle : -RightAngle) -
                     NixieTubeBlock.FacingOf(state).ToYRot();
        (float sin, float cos) = MathF.SinCos(turn * RadiansPerDegree);
        bool isBehind = ((float)x + 0.5f) * sin + ((float)z + 0.5f) * cos > 0.0f;
        float height = face == TubeFace.Ceiling ? CeilingHeight : Height;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x + 0.5f, (float)y + 0.5f, (float)z + 0.5f);
        GlStateManager.Rotatef(turn, 0.0f, 1.0f, 0.0f);
        if (face == TubeFace.Wall || face == TubeFace.WallReversed)
            GlStateManager.Rotatef(face == TubeFace.Wall ? -RightAngle : RightAngle, 0.0f, 0.0f, 1.0f);
        if (tube.FindSignal(state) is { } signal)
        {
            BindTexture(Textures.BlocksLocation);
            BlockLight.Use(tube.Level, tube.Pos);
            SignalLamps.Draw(signal.State, NixieTubeBlock.OutwardOf(state), face == TubeFace.WallReversed);
            BlockLight.Use(tube.Level, tube.Pos);
            GlStateManager.PopMatrix();
            return;
        }

        GlStateManager.DisableLighting();
        GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        Draw(tube.First, -TubeOffset, height, NixieGlow.Get(block.Color), isBehind);
        Draw(tube.Second, TubeOffset, height, NixieGlow.Get(block.Color), isBehind);
        GlStateManager.EnableLighting();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.PopMatrix();
    }

    private void Draw(string letter, float offset, float height, NixieGlow glow, bool isBehind)
    {
        if (string.IsNullOrWhiteSpace(letter))
            return;
        Font font = GetFont();
        float side = isBehind ? -1.0f : 1.0f;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(offset, 0.0f, 0.0f);
        GlStateManager.Scalef(Scale * side, -Scale, Scale);
        GlStateManager.Translatef((font.Width(letter) - ShadowOffset) / -2.0f, -height, 0.0f);
        if (isBehind)
        {
            DrawLetter(font, letter, 0.0f, 0.0f, glow.Dark);
            DrawLetter(font, letter, -ShadowOffset, ShadowDepth, glow.Darkest);
        }
        else
        {
            DrawLetter(font, letter, ShadowOffset, ShadowDepth, glow.Dark);
            DrawLetter(font, letter, 0.0f, 0.0f, glow.Flicker(Jitter.Next(ref _seed) * FlickerShare));
        }

        GlStateManager.PopMatrix();
    }

    private static void DrawLetter(Font font, string letter, float shift, float depth, int color)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(shift, Math.Abs(shift), depth);
        font.Draw(letter, 0, 0, color);
        GlStateManager.PopMatrix();
    }
}
