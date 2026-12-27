using ArcCreate.Kinetics;
using ArcCreate.Trains.Signals;
using ArcCreate.Trains.Targets;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Client.Renderer.BlockEntities;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Tracks;

internal sealed class SignalRenderer : BlockEntityRenderer
{
    private const int BlinkInterval = 40;
    private const int BlinkLength = 3;
    private const float FullBright = 240.0f;

    public override void Render(BlockEntity blockEntity, double x, double y, double z, float a, int breakProgress,
        bool translucent, float alpha, bool useDisplayList)
    {
        if (breakProgress >= 0)
            return;
        var signal = (SignalBlockEntity)blockEntity;
        bool isRed = signal.State == SignalState.Red ||
                     signal.State == SignalState.Invalid && RotationClock.Ticks % BlinkInterval < BlinkLength;
        BindTexture(Textures.BlocksLocation);
        if (isRed)
            GlStateManager.MultiTexCoord2f(FullBright, FullBright);
        else
            BlockLight.Use(signal.Level, signal.Pos);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef((float)x, (float)y, (float)z);
        (isRed ? TrackParts.SignalOn : TrackParts.SignalOff).DrawCentred();
        GlStateManager.PopMatrix();
        if (signal.Marker != SignalMarker.None)
            DrawMarker(signal, (float)x, (float)y, (float)z);
        BlockLight.Use(signal.Level, signal.Pos);
    }

    private static void DrawMarker(SignalBlockEntity signal, float x, float y, float z)
    {
        TrackPick pick = signal.Target.Pick;
        BlockPos offset = pick.Pos - signal.Pos;
        TrackMarker.Draw(signal.Marker == SignalMarker.Double ? TrackParts.DoubleMarker : TrackParts.SignalMarker,
            signal.Level, pick, x + offset.X, y + offset.Y, z + offset.Z);
    }
}
