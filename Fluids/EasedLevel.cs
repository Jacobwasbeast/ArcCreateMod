using System;

namespace ArcCreate.Fluids;

internal sealed class EasedLevel
{
    private const float RegularEase = 0.5f;
    private const float Settled = 1.0f / 512.0f;

    private readonly float _ease;
    private float _last;
    private float _now;
    private bool _isStarted;

    internal EasedLevel(float ease = RegularEase)
    {
        _ease = ease;
    }

    internal float Target { get; private set; }

    internal float Get(float partialTicks) => _last + (_now - _last) * partialTicks;

    internal void Aim(float target)
    {
        Target = target;
        if (_isStarted)
            return;
        _isStarted = true;
        _last = _now = target;
    }

    internal void Tick()
    {
        _last = _now;
        _now = Math.Abs(Target - _now) < Settled ? Target : _now + (Target - _now) * _ease;
    }
}
