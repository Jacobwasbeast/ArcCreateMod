using System;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Sounds;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering.Trains;

internal sealed class WhistleVoice
{
    private const int FirstTicks = 20;
    private const int HeldTicks = 13;
    private const int EndTicks = 6;
    private const int FadeTicks = 3;
    private const float EndRange = 64.0f;

    private readonly Train _train;
    private readonly TrainLoop _high = new(TrainSounds.Whistle);
    private readonly TrainLoop _low = new(TrainSounds.LowWhistle);
    private TrainWhistle? _whistle;
    private int _ticks;

    internal WhistleVoice(Train train)
    {
        _train = train;
    }

    internal void Hold(bool isHeld)
    {
        if (_ticks == 0)
            _whistle = TrainWhistle.Find(_train);
        if (isHeld)
            _ticks = _ticks == 0 ? FirstTicks : HeldTicks;
        else
            _ticks = Math.Min(_ticks, EndTicks);
    }

    internal void Tick(TrainListener listener)
    {
        if (_ticks == 0 || _whistle is not { } whistle)
        {
            Stop();
            return;
        }

        _ticks--;
        if (_ticks == EndTicks - 1)
            PlayEnd(listener, whistle, 1.0f);
        if (_ticks == FirstTicks - 1)
            PlayEnd(listener, whistle, 0.5f);
        float fadeOut = Math.Clamp((FadeTicks - _ticks) / (float)FadeTicks, 0.0f, 1.0f);
        float fadeIn = Math.Clamp((_ticks - (FirstTicks - FadeTicks)) / (float)FadeTicks, 0.0f, 1.0f);
        (whistle.IsLow ? _low : _high).Play(listener.Place, 1.0f - fadeOut - fadeIn, whistle.Pitch);
    }

    internal void Stop()
    {
        _high.Stop();
        _low.Stop();
    }

    private static void PlayEnd(TrainListener listener, TrainWhistle whistle, float volume)
    {
        listener.Body.Level.PlayLocalSound(listener.Place.X, listener.Place.Y, listener.Place.Z,
            whistle.IsLow ? TrainSounds.LowWhistleEnd : TrainSounds.WhistleEnd, SoundSource.Neutral, volume,
            whistle.Pitch, false, EndRange);
    }
}
