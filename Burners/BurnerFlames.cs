using System;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Burners;

internal static class BurnerFlames
{
    private const int SmoulderChance = 4;
    private const int HiddenSmokeChance = 8;
    private const int BurstFlames = 20;
    private const int CaptureFlames = 40;
    private const float CaptureSpread = 0.25f;

    internal static void Smoulder(Level level, BlockPos pos, HeatLevel heat)
    {
        Random random = level.Random;
        if (random.NextInt(SmoulderChance) != 0)
            return;
        bool open = !level.GetBlockState(pos.Above()).GetMaterial().BlocksMotion();
        double x = pos.X + 0.5;
        double y = pos.Y + 0.5;
        double z = pos.Z + 0.5;
        if (open || random.NextInt(HiddenSmokeChance) == 0)
            Show(level, ParticleType.ParticleLargeSmoke, x + Scatter(random, 0.25), y, z + Scatter(random, 0.25), 0.0,
                0.0, 0.0);
        if (!heat.IsAtLeast(HeatLevel.Fading))
            return;
        Vec3 out1 = Sideways(random);
        double reach = (open ? 0.25 : 0.5) + random.NextDouble() * 0.125;
        double rise = open ? 0.0625 : random.NextDouble() * 0.0125;
        Show(level, FlameOf(heat == HeatLevel.Seething), x + out1.X * reach, y + out1.Y * reach + 0.5,
            z + out1.Z * reach, 0.0, rise, 0.0);
    }

    internal static void Burst(Level level, BlockPos pos, bool soul)
    {
        Random random = level.Random;
        for (int i = 0; i < BurstFlames; i++)
        {
            Vec3 way = Sideways(random);
            double reach = 0.5 + random.NextDouble() * 0.125;
            Show(level, FlameOf(soul), pos.X + 0.5 + way.X * reach, pos.Y + 0.625 + way.Y * reach,
                pos.Z + 0.5 + way.Z * reach, way.X / 32.0, way.Y / 32.0, way.Z / 32.0);
        }
    }

    internal static void Capture(Level level, double x, double y, double z)
    {
        Random random = level.Random;
        for (int i = 0; i < CaptureFlames; i++)
        {
            double xd = Scatter(random, CaptureSpread);
            double zd = Scatter(random, CaptureSpread);
            Show(level, ParticleType.ParticleFlame, x, y, z, xd, Scatter(random, CaptureSpread), zd);
            double length = Math.Max(Math.Sqrt(xd * xd + zd * zd), 1.0E-4) * 2.0;
            Show(level, ParticleType.ParticleSmoke, x + xd / length, y, z + zd / length, 0.0, -0.125, 0.0);
        }
    }

    private static ParticleType FlameOf(bool soul)
    {
        return soul ? ParticleType.ParticleSoulFireFlame : ParticleType.ParticleFlame;
    }

    private static Vec3 Sideways(Random random)
    {
        return new Vec3(Scatter(random, 1.0), Scatter(random, 0.25), Scatter(random, 1.0)).Normalize();
    }

    private static double Scatter(Random random, double width) => (random.NextDouble() - 0.5) * width;

    private static void Show(Level level, ParticleType type, double x, double y, double z, double xd, double yd,
        double zd)
    {
        level.AddParticle(type, x, y, z, xd, yd, zd, Array.Empty<int>());
    }
}
