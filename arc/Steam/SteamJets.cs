using System;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Steam;

internal static class SteamJets
{
    private const float Spread = 0.5f;
    private const float Start = 0.5f;
    private const float Pull = 0.75f;

    internal static void Emit(Level level, BlockPos pos, Direction towards)
    {
        (float sin, float cos) = MathF.SinCos(level.Random.NextFloat() * MathF.Tau);
        Direction first = AxisMath.Positive(AxisMath.Across(towards.Axis, true));
        Direction second = AxisMath.Positive(AxisMath.Across(towards.Axis, false));
        float x = towards.StepX + (first.StepX * sin + second.StepX * cos) * Spread;
        float y = towards.StepY + (first.StepY * sin + second.StepY * cos) * Spread;
        float z = towards.StepZ + (first.StepZ * sin + second.StepZ * cos) * Spread;
        Emit(level, pos.X + 0.5 + x * Start, pos.Y + 0.5 + y * Start, pos.Z + 0.5 + z * Start,
            x - towards.StepX * Pull, y - towards.StepY * Pull, z - towards.StepZ * Pull);
    }

    internal static void Emit(Level level, double x, double y, double z, double towardsX, double towardsY,
        double towardsZ)
    {
        level.AddParticle(CreateSteam.Jet, x, y, z, towardsX, towardsY, towardsZ, Array.Empty<int>());
    }
}
