using ArcCreate.Kinetics;
using ArcCreate.Trains.Signals;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Tracks;

internal static class SignalLamps
{
    private const int BlinkInterval = 40;
    private const int BlinkLength = 3;
    private const int SourceAlpha = 4;
    private const int OneMinusSourceAlpha = 5;
    private const int One = 1;
    private const float FullBright = 240.0f;
    private const float HalfTurn = 180.0f;
    private const float LampOffset = 4.0f / 16.0f;
    private const float LampDrop = -0.5f / 16.0f;
    private const float LongLamp = 4.0f;
    private const float LongGlow = 5.125f;
    private const float ShortGlow = 2.0f;
    private const float TubeScale = 17.0f / 16.0f;

    internal static bool IsRed(SignalState state)
    {
        return state == SignalState.Red ||
               state == SignalState.Invalid && RotationClock.Ticks % BlinkInterval < BlinkLength;
    }

    internal static void Draw(SignalState state, Direction outward, bool isReversed)
    {
        bool isHanging = outward == Direction.Down;
        if (isHanging)
            GlStateManager.Rotatef(HalfTurn, 0.0f, 0.0f, 1.0f);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(-0.5f, -0.5f, -0.5f);
        TrackParts.LampPanel.DrawCentred();
        GlStateManager.PopMatrix();
        if (IsRed(state))
            DrawLamp(TrackParts.RedLamp, true, outward, isHanging || isReversed);
        else if (state is SignalState.Yellow or SignalState.Green)
            DrawLamp(state == SignalState.Yellow ? TrackParts.YellowLamp : TrackParts.GreenLamp, false, outward,
                isHanging || isReversed);
    }

    private static void DrawLamp(LampParts lamp, bool isRed, Direction outward, bool isReversed)
    {
        bool isWide = isRed ^ outward.Axis.IsHorizontal();
        float longSide = lamp.IsLong ? LongLamp : 1.0f;
        float longGlow = lamp.IsLong ? LongGlow : ShortGlow;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(isRed == isReversed ? LampOffset : -LampOffset, LampDrop, 0.0f);
        GlStateManager.DisableLighting();
        GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        GlStateManager.EnableBlend();
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        Draw(TrackParts.LampCore, isWide ? longSide : 1.0f, isWide ? 1.0f : longSide, 1.0f);
        GlStateManager.BlendFunc(One, One);
        Draw(lamp.Glow, isWide ? longGlow : ShortGlow, isWide ? ShortGlow : longGlow, ShortGlow);
        Draw(lamp.Tube, TubeScale, TubeScale, TubeScale);
        GlStateManager.BlendFunc(SourceAlpha, OneMinusSourceAlpha);
        GlStateManager.DisableBlend();
        GlStateManager.EnableLighting();
        GlStateManager.PopMatrix();
    }

    private static void Draw(SpinningPart part, float x, float y, float z)
    {
        GlStateManager.PushMatrix();
        GlStateManager.Scalef(x, y, z);
        part.DrawCentred();
        GlStateManager.PopMatrix();
    }
}
