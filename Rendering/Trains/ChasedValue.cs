using System;

namespace ArcCreate.Rendering.Trains;

internal sealed class ChasedValue
{
    private readonly float _ease;
    private readonly float _fastest;

    internal ChasedValue(float ease, float fastest)
    {
        _ease = ease;
        _fastest = fastest;
    }

    internal float Value { get; private set; }

    internal void Chase(float target) => Value += Math.Clamp((target - Value) * _ease, -_fastest, _fastest);
}
