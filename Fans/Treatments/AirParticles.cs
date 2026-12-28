using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Treatments;

internal static class AirParticles
{
    internal static void Show(Level level, ParticleType type, double x, double y, double z, double xd = 0.0,
        double yd = 0.0, double zd = 0.0)
    {
        level.AddParticle(type, x, y, z, xd, yd, zd, Array.Empty<int>());
    }

    internal static float Scatter(Level level, float width) => (level.Random.NextFloat() - 0.5f) * width;
}
