using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Stations;

internal sealed class StationFlag
{
    private const float Step = 0.1f;
    private const float Settled = 0.15f;
    private const float RaisingPitch = 2.0f;
    private const float LoweringPitch = 1.5f;
    private const float LoweringVolume = 0.75f;

    private const int Wiggles = 4;
    private const float WiggleSize = 1.0f / 8.0f;
    private const float WiggleFade = 8.0f;

    private readonly Action<Level, BlockPos, float, float> _soundRaising;
    private readonly Action<Level, BlockPos, float, float> _soundLowered;
    private float _height;
    private float _previous;
    private bool _isRaised;

    internal StationFlag(Action<Level, BlockPos, float, float> soundRaising,
        Action<Level, BlockPos, float, float> soundLowered)
    {
        _soundRaising = soundRaising;
        _soundLowered = soundLowered;
    }

    private bool IsRising => _isRaised && _height < 1.0f;

    internal float GetHeight(float partialTicks) => _previous + (_height - _previous) * partialTicks;

    internal float GetTurn(float partialTicks)
    {
        float height = GetHeight(partialTicks);
        float turn = MathF.Pow(Math.Min(height * 5.0f, 1.0f), 2.0f);
        if (!IsRising || turn < 1.0f)
            return turn;
        float wiggle = (height - 0.2f) / 0.8f;
        return turn + MathF.Sin(wiggle * 2.0f * MathF.PI * Wiggles) * WiggleSize / Math.Max(1.0f, WiggleFade * wiggle);
    }

    internal void Tick(Level level, BlockPos pos, bool isRaised)
    {
        float target = _isRaised ? 1.0f : 0.0f;
        if (_isRaised != isRaised && (!_isRaised || _height == target))
        {
            _isRaised = isRaised;
            if (isRaised)
                _soundRaising(level, pos, 1.0f, RaisingPitch);
        }
        _previous = _height;
        _height = _isRaised ? Math.Min(1.0f, _height + Step) : Math.Max(0.0f, _height - Step);
        if (!_isRaised && _previous > Settled && _height <= Settled)
            _soundLowered(level, pos, LoweringVolume, LoweringPitch);
    }
}
