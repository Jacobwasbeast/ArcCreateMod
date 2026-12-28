using System;
using Arc.Api.Client.Sound;
using ArcCreate.Settings.Client;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Soundscapes;

internal sealed class Soundscape
{
    private const float FullAt = 150.0f;
    private const float QuietestVolume = 0.025f;
    private const double NearVolume = 2.0;

    private readonly MachineNoise _noise;
    private SoundLoop _loop;
    private Level _level;
    private int _counting;
    private (double X, double Y, double Z) _sum;
    private int _count;
    private (double X, double Y, double Z) _middle;
    private float _pitch;
    private float _volume;

    internal Soundscape(MachineNoise noise)
    {
        _noise = noise;
    }

    internal void Add(Level level, BlockPos pos, float pitch)
    {
        if (_count == 0 && _counting == 0)
            _pitch = pitch;
        _level = level;
        _counting++;
        _sum = (_sum.X + pos.X + 0.5, _sum.Y + pos.Y + 0.5, _sum.Z + pos.Z + 0.5);
    }

    internal void Tick(int ticks)
    {
        _count = _counting;
        _counting = 0;
        if (_count == 0)
        {
            _level = null;
            return;
        }

        _middle = (_sum.X / _count, _sum.Y / _count, _sum.Z / _count);
        _sum = default;
        float loudest = ClientOptions.LoudestSound;
        double distance = SoundscapeMixer.FindDistance(_level, _middle.X, _middle.Y, _middle.Z);
        _volume = Math.Clamp(_count / FullAt, Math.Min(QuietestVolume, loudest), loudest) *
                  (float)Math.Max(0.0, NearVolume * (1.0 - distance / SoundscapeMixer.Range));
        if (_noise.Loop != null && (_loop == null || _loop.IsStopped()))
            _loop = SoundLoop.Play(new SoundLoop(_noise.Loop.Sound, SoundSource.Ambient, Follow));
        foreach (NoiseLayer layer in _noise.Repeats)
            if (ticks % layer.Interval == 0)
                _level.PlayLocalSound(_middle.X, _middle.Y, _middle.Z, layer.Sound, SoundSource.Ambient,
                    _volume * layer.Volume, _pitch * layer.Pitch, true, (float)SoundscapeMixer.Range);
    }

    private void Follow(SoundLoop loop)
    {
        if (_count == 0)
        {
            loop.Stop();
            return;
        }

        loop.X = (float)_middle.X;
        loop.Y = (float)_middle.Y;
        loop.Z = (float)_middle.Z;
        loop.Volume = _volume * _noise.Loop.Volume;
        loop.Pitch = _pitch * _noise.Loop.Pitch;
    }
}
