using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions;

internal static class ContraptionSounds
{
    private const float Range = 16.0f;

    internal static void PlayAssembled(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.WoodenTrapdoorOpen, SoundSource.Blocks, 0.5f, 0.5f, Range);
        level.PlaySound(null, pos, SoundEvents.ChestOpen, SoundSource.Blocks, 0.045f, 0.74f, Range);
    }

    internal static void PlayDisassembled(Level level, BlockPos pos)
    {
        level.PlaySound(null, pos, SoundEvents.IronTrapdoorClose, SoundSource.Blocks, 0.35f, 0.75f, Range);
    }

    internal static void ShowAssembled(Level level, BlockPos pos, float volume, float pitch)
    {
        Show(level, pos, SoundEvents.WoodenTrapdoorOpen, 0.5f * volume, 0.5f * pitch);
        Show(level, pos, SoundEvents.ChestOpen, 0.045f * volume, 0.74f * pitch);
    }

    internal static void ShowDisassembled(Level level, BlockPos pos, float volume, float pitch)
    {
        Show(level, pos, SoundEvents.IronTrapdoorClose, 0.35f * volume, 0.75f * pitch);
    }

    private static void Show(Level level, BlockPos pos, SoundEvent sound, float volume, float pitch)
    {
        level.PlayLocalSound(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, sound, SoundSource.Blocks, volume, pitch, false,
            Range);
    }
}
