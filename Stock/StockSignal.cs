using System;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Stock;

internal static class StockSignal
{
    internal const int SentEvent = 1;
    internal const int RefusedEvent = 2;
    private const float SoundRange = 16.0f;

    internal static void Show(Level level, double x, double y, double z, bool isUpright, float volume, float pitch)
    {
        level.PlayLocalSound(x, y, z, CreateStock.LinkSound, SoundSource.Blocks, volume, pitch, false, SoundRange);
        level.AddParticle(CreateStock.Waves, x, y, z, 0.0, isUpright ? 1.0 : -1.0, 0.0, Array.Empty<int>());
    }
}
