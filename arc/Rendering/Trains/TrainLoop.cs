using Arc.Api.Client.Sound;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering.Trains;

internal sealed class TrainLoop
{
    private const float Quietest = 0.0001f;

    private readonly SoundEvent _sound;
    private SoundLoop _loop;
    private Vector3d _place;
    private float _volume;
    private float _pitch;

    internal TrainLoop(SoundEvent sound)
    {
        _sound = sound;
    }

    internal void Play(Vector3d place, float volume, float pitch)
    {
        if (volume < Quietest)
        {
            Stop();
            return;
        }

        _place = place;
        _volume = volume;
        _pitch = pitch;
        if (_loop == null || _loop.IsStopped())
            _loop = SoundLoop.Play(new SoundLoop(_sound, SoundSource.Neutral, Follow));
    }

    internal void Stop()
    {
        _loop?.Stop();
        _loop = null;
    }

    private void Follow(SoundLoop loop)
    {
        loop.X = (float)_place.X;
        loop.Y = (float)_place.Y;
        loop.Z = (float)_place.Z;
        loop.Volume = _volume;
        loop.Pitch = _pitch;
    }
}
