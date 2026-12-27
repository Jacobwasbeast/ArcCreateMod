using ConsolesForever.Blocks;

namespace ArcCreate.Materials;

internal static class CreateSoundTypes
{
    internal static SoundType Copper { get; } = new(SoundType.Metal.Volume, SoundType.Metal.Pitch,
        SoundType.Metal.BreakSound, SoundType.Metal.StepSound, SoundType.Metal.PlaceSound, SoundType.Metal.HitSound,
        SoundType.Metal.FallSound);
}
