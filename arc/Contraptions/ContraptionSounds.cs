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
}
