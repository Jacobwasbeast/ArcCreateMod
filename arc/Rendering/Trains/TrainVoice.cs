using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Steam;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Sounds;
using ConsolesForever.Entities;
using ConsolesForever.Sounds;

namespace ArcCreate.Rendering.Trains;

internal sealed class TrainVoice
{
    private const float Quietest = 1.0f / 512.0f;
    private const float FullDistance = 100.0f;
    private const double NearDistance = 3.0;
    private const double FadeDistance = 64.0;
    private const float LeavingShare = 50.0f;
    private const float ComingShare = 200.0f;
    private const float StillSpeed = 0.002f;
    private const float MovingSpeed = 0.01f;
    private const float LeastPressure = 0.1f;
    private const float SteamRange = 32.0f;
    private const float ReleaseRange = 16.0f;

    private readonly MovingTrain _train;
    private readonly ChasedValue _speed = new(0.25f, 0.05f);
    private readonly ChasedValue _distance = new(0.25f, 50.0f);
    private readonly ChasedValue _approach = new(0.25f, 10.0f);
    private readonly ChasedValue _seated = new(0.1f, 1.0f);
    private readonly float _pitchDrop;
    private readonly TrainLoop _rumble = new(TrainSounds.Rumble);
    private readonly TrainLoop _wheels = new(TrainSounds.Wheels);
    private readonly TrainLoop _muffledWheels = new(TrainSounds.MuffledWheels);
    private int _ticks;

    internal TrainVoice(MovingTrain train)
    {
        _train = train;
        _pitchDrop = Math.Abs(train.Train.Id % 13 * 10 % 13) / 36.0f;
    }

    internal bool HasArrived { get; private set; } = true;

    internal void Tick(TrainListener listener)
    {
        _ticks++;
        Vector3d motion = listener.Body.Moved;
        float speed = (float)motion.Length;
        if (speed > MovingSpeed)
            HasArrived = false;
        HasArrived |= listener.Body.Contraption is { IsStalled: true };
        Entity player = listener.Player;
        Vector3d relative = motion - new Vector3d(player.X - player.Xo, player.Y - player.Yo, player.Z - player.Zo);
        double heading = listener.Towards.Normalize().Dot(relative.Normalize());
        _speed.Chase(speed);
        double fade = Math.Clamp((listener.Distance - NearDistance) / FadeDistance, 0.0, 1.0);
        _distance.Chase((float)(1.0 - fade) * FullDistance);
        float coming = (float)Math.Clamp(0.5 * (heading + 1.0), 0.0, 1.0);
        _approach.Chase(LeavingShare + (ComingShare - LeavingShare) * coming);
        _seated.Chase(player.GetVehicle() is CarriageEntity ? 1.0f : 0.0f);
        float volume = Math.Min(Math.Min(_speed.Value, _distance.Value / FullDistance),
            _approach.Value / 300.0f + 0.0125f);
        Puff(listener, volume);
        if (!HasArrived && _speed.Value < StillSpeed && _train.PressureShare > LeastPressure)
            Release(listener);
        Roll(listener.Place, Math.Min(volume, _distance.Value / 1000.0f));
    }

    internal void Stop()
    {
        _rumble.Stop();
        _wheels.Stop();
        _muffledWheels.Stop();
    }

    private void Puff(TrainListener listener, float volume)
    {
        volume *= (1.0f - _seated.Value * 0.35f) * 0.75f;
        if ((_ticks + 3) % 4 == 0)
            Play(listener, CreateSteam.SteamSound, volume * ((_ticks + 7) % 8 == 0 ? 0.75f : 0.45f), 1.17f, SteamRange);
        if (_ticks % 16 == 0)
            Play(listener, CreateSteam.SteamSound, volume * 1.5f, 0.8f, SteamRange);
    }

    private void Release(TrainListener listener)
    {
        HasArrived = true;
        float volume = _train.PressureShare;
        Play(listener, SoundEvents.LavaExtinguish, 0.25f * volume, 0.78f, ReleaseRange);
        Play(listener, SoundEvents.WoodenTrapdoorClose, 0.2f * volume, 1.5f, ReleaseRange);
        Play(listener, CreateSteam.SteamSound, 0.75f * volume, 0.5f, SteamRange);
    }

    private void Roll(Vector3d place, float volume)
    {
        float seated = _seated.Value;
        float pitch = Math.Clamp(_speed.Value * 2.0f + 0.25f, 0.75f, 1.95f) - _pitchDrop;
        float wheels = Math.Min(volume, Math.Max((_speed.Value - 0.25f) / 4.0f + 0.01f, 0.0f));
        _rumble.Play(place, (1.0f - seated * 0.65f) * volume / 2.0f, pitch * 1.5f);
        _wheels.Play(place, wheels * (1.0f - seated) * 1.5f, 1.0f);
        _muffledWheels.Play(place, wheels * seated, 1.0f);
    }

    private static void Play(TrainListener listener, SoundEvent sound, float volume, float pitch, float range)
    {
        if (volume < Quietest)
            return;
        listener.Body.Level.PlayLocalSound(listener.Place.X, listener.Place.Y, listener.Place.Z, sound,
            SoundSource.Neutral, volume, pitch, false, range);
    }
}
