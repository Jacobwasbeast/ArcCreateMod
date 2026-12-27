using System;
using Arc.Api.Client.Models;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Contraptions;

internal static class ElevatorBelt
{
    private const float TextureWidth = 16.0f;
    private const float TextureHeight = 32.0f;
    private const float CoilStart = 3.0f / 16.0f;
    private const float HalfTurn = 180.0f;
    private const float QuarterCell = 0.25f;

    private static readonly ScrollingSurface s_coil = new("block/elevator_pulley/rope_coil", TextureWidth,
        TextureHeight);

    private static readonly ScrollingSurface s_belt = new("block/elevator_pulley/rope", TextureWidth, TextureHeight);

    private static readonly ScrollingSurface s_halfBelt = new("block/elevator_pulley/rope_half", TextureWidth,
        TextureHeight);

    private static readonly SpinningPart s_magnet = new("block/elevator_pulley/pulley_magnet", Direction.UP);
    private static readonly StandaloneTexture s_coilTexture = new("block/elevator_pulley_coil_scroll");
    private static readonly StandaloneTexture s_beltTexture = new("block/elevator_pulley_belt_scroll");

    internal static void Request(ModelLoadingContext context)
    {
        s_coil.Request(context);
        s_belt.Request(context);
        s_halfBelt.Request(context);
        s_magnet.Request(context);
    }

    internal static void Draw(Level level, BlockPos pos, Direction facing, float x, float y, float z, float offset,
        bool isRunning)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        GlStateManager.Rotatef(-facing.ToYRot(), 0.0f, 1.0f, 0.0f);
        s_coilTexture.Bind();
        float turned = offset + CoilStart;
        s_coil.Draw(0.0f, offset == 0.0f ? 0.0f : -turned - MathF.Floor(turned * -2.0f) / 2.0f);
        GlStateManager.Rotatef(HalfTurn, 0.0f, 1.0f, 0.0f);
        if (offset != 0.0f)
            DrawBelt(level, pos, offset, isRunning);
        if (isRunning || offset == 0.0f)
        {
            Minecraft.GetInstance().Textures.BindTexture(Textures.BlocksLocation);
            BlockLight.Use(level, pos.Below((int)offset));
            GlStateManager.Translatef(0.0f, -offset, 0.0f);
            s_magnet.DrawHere(Direction.UP);
        }

        GlStateManager.PopMatrix();
    }

    private static void DrawBelt(Level level, BlockPos pos, float offset, bool isRunning)
    {
        float along = -(offset + 0.5f);
        float scroll = (along - MathF.Floor(along)) / 2.0f;
        s_beltTexture.Bind();
        float part = offset % 1.0f;
        if (part is < QuarterCell or > 1.0f - QuarterCell)
            DrawPart(s_halfBelt, level, pos, part > 0.5f ? part - 1.0f : part, scroll);
        if (!isRunning)
            return;
        for (int i = 0; i < offset - QuarterCell; i++)
            DrawPart(s_belt, level, pos, offset - i, scroll);
    }

    private static void DrawPart(ScrollingSurface belt, Level level, BlockPos pos, float depth, float scroll)
    {
        BlockLight.Use(level, pos.Below((int)depth));
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(0.0f, -depth, 0.0f);
        belt.Draw(0.0f, scroll);
        GlStateManager.PopMatrix();
    }
}
