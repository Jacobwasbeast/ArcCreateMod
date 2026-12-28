using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment.Toolboxes;

internal sealed class ToolboxLid
{
    private const float Pace = 0.2f;
    private const float Shut = 1.0f / 16.0f;
    private const float DoorVolume = 0.25f;
    private const float ChestVolume = 0.1f;
    private const float DoorPitch = 1.2f;
    private const float ChestPitch = 1.1f;
    private const float PitchSpread = 0.1f;
    private const float Range = 16.0f;

    private float _lid;
    private float _oldLid;
    private float _drawers;
    private float _oldDrawers;
    private bool _wasOpen;

    internal float GetLid(float partialTicks) => _oldLid + (_lid - _oldLid) * partialTicks;

    internal float GetDrawers(float partialTicks) => _oldDrawers + (_drawers - _oldDrawers) * partialTicks;

    internal void Tick(Level level, BlockPos pos, bool isOpen)
    {
        float target = isOpen ? 1.0f : 0.0f;
        _oldLid = _lid;
        _oldDrawers = _drawers;
        _lid = _lid < target ? Math.Min(target, _lid + Pace) : Math.Max(target, _lid - Pace);
        _drawers += (target - _drawers) * Pace;
        if (isOpen && !_wasOpen)
        {
            Play(level, pos, SoundEvents.IronDoorOpen, DoorVolume, DoorPitch);
            Play(level, pos, SoundEvents.ChestOpen, ChestVolume, ChestPitch);
        }
        else if (!isOpen && _wasOpen)
            Play(level, pos, SoundEvents.ChestClose, ChestVolume, ChestPitch);

        if (!isOpen && _oldLid > Shut && _lid < Shut)
            Play(level, pos, SoundEvents.IronDoorClose, DoorVolume, DoorPitch);
        _wasOpen = isOpen;
    }

    private static void Play(Level level, BlockPos pos, SoundEvent sound, float volume, float pitch)
    {
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, sound, SoundSource.Blocks, volume,
            pitch + level.Random.NextFloat() * PitchSpread, true, Range);
    }
}
