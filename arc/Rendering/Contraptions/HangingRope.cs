using Arc.Api.Client.Models;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Contraptions;

internal sealed class HangingRope
{
    private const float CoilTextureWidth = 16.0f;
    private const float CoilTextureHeight = 32.0f;
    private const float CoilStart = 3.0f / 16.0f;
    private const float QuarterTurn = 90.0f;
    private const float HalfMagnetReach = 0.25f;
    private const float HalfRopeStart = 0.75f;

    private readonly ScrollingSurface _coil;
    private readonly StandaloneTexture _coilTexture;
    private readonly SpinningPart _rope;
    private readonly SpinningPart _halfRope;
    private readonly SpinningPart _end;
    private readonly SpinningPart _halfEnd;

    private HangingRope(string coil, string coilTexture, string rope, string halfRope, string end, string halfEnd)
    {
        _coil = new ScrollingSurface(coil, CoilTextureWidth, CoilTextureHeight);
        _coilTexture = new StandaloneTexture(coilTexture);
        _rope = new SpinningPart(rope, Direction.UP);
        _halfRope = new SpinningPart(halfRope, Direction.UP);
        _end = new SpinningPart(end, Direction.UP);
        _halfEnd = new SpinningPart(halfEnd, Direction.UP);
    }

    internal static HangingRope Pulley { get; } = new("block/rope_pulley/rope_coil",
        "block/rope_pulley_coil_scroll", "block/rope_pulley/rope", "block/rope_pulley/rope_half",
        "block/rope_pulley/pulley_magnet", "block/rope_pulley/rope_half_magnet");

    internal static HangingRope Hose { get; } = new("block/hose_pulley/hose_coil",
        "block/hose_pulley_coil_scroll", "block/hose_pulley/rope", "block/hose_pulley/rope_half",
        "block/hose_pulley/pulley_magnet", "block/hose_pulley/rope_half_magnet");

    internal static void Request(ModelLoadingContext context)
    {
        foreach (HangingRope rope in new[] { Pulley, Hose })
        {
            rope._coil.Request(context);
            foreach (SpinningPart part in new[] { rope._rope, rope._halfRope, rope._end, rope._halfEnd })
                part.Request(context);
        }
    }

    internal void DrawRope(Level level, BlockPos pos, float x, float y, float z, float offset, bool isRunning)
    {
        if (isRunning || offset == 0.0f)
            DrawPart(offset > HalfMagnetReach ? _end : _halfEnd, level, pos, x, y, z, offset);
        float part = offset % 1.0f;
        if (offset > HalfRopeStart && part is < HalfMagnetReach or > HalfRopeStart)
            DrawPart(_halfRope, level, pos, x, y, z, part > HalfRopeStart ? part - 1.0f : part);
        if (!isRunning)
            return;
        for (int i = 0; i < offset - 1.0f - HalfMagnetReach; i++)
            DrawPart(_rope, level, pos, x, y, z, offset - i - 1.0f);
    }

    internal void DrawCoil(float x, float y, float z, DirectionAxis axis, float offset)
    {
        float turned = offset / 2.0f + CoilStart;
        float scroll = -turned - System.MathF.Floor(turned * -2.0f) / 2.0f;
        _coilTexture.Bind();
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x + 0.5f, y + 0.5f, z + 0.5f);
        if (axis == DirectionAxis.X)
            GlStateManager.Rotatef(QuarterTurn, 0.0f, 1.0f, 0.0f);
        _coil.Draw(0.0f, scroll);
        GlStateManager.PopMatrix();
    }

    private static void DrawPart(SpinningPart part, Level level, BlockPos pos, float x, float y, float z,
        float offset)
    {
        BlockLight.Use(level, pos.Below((int)offset));
        part.Draw(x, y - offset, z, Direction.UP, DirectionAxis.Y, 0.0f);
    }
}
