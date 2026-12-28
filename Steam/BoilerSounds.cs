using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Steam;

internal sealed class BoilerSounds
{
    private const float FullVolume = 3.0f;
    private const int QuietEngines = 2;
    private const int EnginesPerStep = 6;
    private const float HighestPitch = 1.18f;
    private const float PitchSpread = 0.25f;
    private const float PuffVolume = 0.1f;
    private const float SteamVolume = 1.0f / 16.0f;
    private const float SteamPitch = 0.8f;
    private const float PuffRange = 16.0f;
    private const float SteamRange = 32.0f;

    private readonly Boiler _boiler;
    private readonly SoundPool[] _pools = new SoundPool[Direction.Values.Count];

    internal BoilerSounds(Boiler boiler)
    {
        _boiler = boiler;
    }

    internal void Add(BlockPos pos, Direction side)
    {
        _pools[side.Data3D] ??= new SoundPool(Play);
        _pools[side.Data3D].Add(pos);
    }

    internal void Tick(Level level)
    {
        foreach (SoundPool pool in _pools)
            pool?.Tick(level);
    }

    private void Play(Level level, BlockPos pos)
    {
        float volume = FullVolume / Math.Max(QuietEngines, _boiler.Engines / EnginesPerStep);
        level.PlayLocalSound(pos.X, pos.Y, pos.Z, SoundEvents.FireExtinguish, SoundSource.Blocks,
            volume * PuffVolume, HighestPitch - level.Random.NextFloat() * PitchSpread, false, PuffRange);
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, CreateSteam.SteamSound, SoundSource.Neutral,
            volume * SteamVolume, SteamPitch, false, SteamRange);
    }
}
