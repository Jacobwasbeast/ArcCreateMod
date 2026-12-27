using System;
using ArcCreate.Contraptions;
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

    private float _height;
    private float _previous;
    private bool _isRaised;

    internal bool IsRising => _isRaised && _height < 1.0f;

    internal float GetHeight(float partialTicks) => _previous + (_height - _previous) * partialTicks;

    internal void Tick(Level level, BlockPos pos, bool isRaised)
    {
        float target = _isRaised ? 1.0f : 0.0f;
        if (_isRaised != isRaised && (!_isRaised || _height == target))
        {
            _isRaised = isRaised;
            if (isRaised)
                ContraptionSounds.ShowDisassembled(level, pos, 1.0f, RaisingPitch);
        }
        _previous = _height;
        _height = _isRaised ? Math.Min(1.0f, _height + Step) : Math.Max(0.0f, _height - Step);
        if (!_isRaised && _previous > Settled && _height <= Settled)
            ContraptionSounds.ShowAssembled(level, pos, LoweringVolume, LoweringPitch);
    }
}
