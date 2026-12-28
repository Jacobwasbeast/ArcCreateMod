using System;
using ConsolesForever.Client.Players;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering.Equipment;

internal sealed class GripSwing
{
    private const float Start = 0.95f;
    private const float SlowestDecay = 0.8f;
    private const float FastestDecay = 0.99f;

    private static readonly GripSwing[] s_swings = { new(), new(), new(), new() };

    private float _stretch;
    private float _before;

    internal static GripSwing Of(LocalPlayer player) => s_swings[player.UserIndex];

    internal static void TickAll()
    {
        foreach (GripSwing swing in s_swings)
            swing.Tick();
    }

    internal void Follow(float swingProgress)
    {
        if (swingProgress > 0.0f && 1.0f - swingProgress > _stretch)
            _stretch = Start;
    }

    internal float Get(float partialTicks)
    {
        float stretch = Mth.Lerp(_before, _stretch, partialTicks);
        return stretch * stretch * stretch;
    }

    private void Tick()
    {
        _before = _stretch;
        _stretch *= Math.Clamp(_stretch, SlowestDecay, FastestDecay);
    }
}
