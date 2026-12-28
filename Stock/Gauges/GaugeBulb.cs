using System;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeBulb
{
    private const float Pace = 0.175f;
    private const float Close = 1.0f / 512.0f;

    private float _glow;
    private float _last;

    internal float Get(float partialTicks) => _last + (_glow - _last) * partialTicks;

    internal void Flash() => _glow = _last = 1.0f;

    internal void Tick(bool isLit)
    {
        float target = isLit ? 1.0f : 0.0f;
        _last = _glow;
        _glow = Math.Abs(target - _glow) < Close ? target : _glow + (target - _glow) * Pace;
    }
}
