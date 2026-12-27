using ArcCreate.Steam;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Equipment;

internal static class EquipmentSounds
{
    internal const float Range = 16.0f;
    private const float ConfirmVolume = 0.5f;
    private const float ConfirmPitch = 0.8f;
    private const float DenyPitch = 0.5f;

    internal static void Confirm(Level level, BlockPos pos, float volume = 1.0f, float pitch = 1.0f)
    {
        level.PlaySound(null, pos, SoundEvents.NoteBell, SoundSource.Players, ConfirmVolume * volume,
            ConfirmPitch * pitch, Range);
    }

    internal static void ConfirmLocally(Level level, BlockPos pos, float volume = 1.0f, float pitch = 1.0f)
    {
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, SoundEvents.NoteBell, SoundSource.Players,
            ConfirmVolume * volume, ConfirmPitch * pitch, false, Range);
    }

    internal static void Deny(Level level, BlockPos pos, float volume = 1.0f, float pitch = 1.0f)
    {
        level.PlaySound(null, pos, SoundEvents.NoteBass, SoundSource.Players, volume, DenyPitch * pitch, Range);
    }

    internal static void Hiss(Player player, float volume, float pitch)
    {
        player.Level.PlaySound(null, new BlockPos(player), CreateSteam.SteamSound, SoundSource.Neutral, volume, pitch,
            Range);
    }
}
