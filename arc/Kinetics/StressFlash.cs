using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Kinetics;

internal sealed class StressFlash
{
    private const int Delay = 2;
    private const float FadePerTick = 0.1f;
    private const float FaintestStrength = 1.0f / 128.0f;
    private const float SmokeSpread = 0.2f;
    private const int SmokeCount = 5;
    private const float CloudSpread = 0.075f;
    private const int CloudCount = 2;

    private int _untilFlash;

    internal float Strength { get; private set; }

    internal void Trigger() => _untilFlash = _untilFlash == 0 ? Delay : 0;

    internal void Tick(Level level, BlockPos pos, bool isOverstressed)
    {
        if (_untilFlash > 0 && --_untilFlash == 0)
        {
            Strength = isOverstressed ? 1.0f : -1.0f;
            if (isOverstressed)
                Spawn(level, pos, ParticleType.ParticleSmoke, SmokeSpread, SmokeCount);
            else
                Spawn(level, pos, ParticleType.ParticleCloud, CloudSpread, CloudCount);
        }

        Strength -= Strength * FadePerTick;
        if (MathF.Abs(Strength) < FaintestStrength)
            Strength = 0.0f;
    }

    private static void Spawn(Level level, BlockPos pos, ParticleType type, float spread, int count)
    {
        for (int i = 0; i < count; i++)
            level.AddParticle(type, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, Scatter(level.Random, spread),
                Scatter(level.Random, spread), Scatter(level.Random, spread), Array.Empty<int>());
    }

    private static float Scatter(Random random, float spread) => (random.NextFloat() - 0.5f) * 2.0f * spread;
}
