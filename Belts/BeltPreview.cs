using System;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Belts;

internal static class BeltPreview
{
    private const double Reach = 5.0;
    private const int IdleInterval = 50;
    private const int LineInterval = 10;
    private const float IdleSpread = 0.25f;
    private const float DotSpacing = 1.0f / 16.0f;
    private const double Strong = 0.9;
    private const double Weak = 0.3;
    private const double Blue = 0.5;

    internal static void Show(Level level, Player player, BlockPos first)
    {
        HitResult hit = player.Pick(Reach, 1.0f);
        if (hit == null || hit.Type != HitResultType.Block)
        {
            if (level.Random.NextInt(IdleInterval) == 0)
                ShowDot(level, first.X + 0.5 + Scatter(level), first.Y + 0.5 + Scatter(level),
                    first.Z + 0.5 + Scatter(level), true);
            return;
        }

        BlockPos aimed = hit.AsBlockPos;
        if (!BeltChain.IsShaft(level, aimed))
            aimed = aimed.Relative(hit.Direction);
        int longest = KineticSettings.LongestBelt.Value;
        if (first.DistSqr(aimed) >= longest * longest)
            return;
        DirectionAxis axis = BeltChain.AxisOf(level.GetBlockState(first));
        BlockPos offset = Flatten(axis, aimed - first);
        int length = Math.Max(Math.Abs(offset.X), Math.Max(Math.Abs(offset.Y), Math.Abs(offset.Z)));
        if (length == 0)
            return;
        BlockPos step = FindStep(axis, offset);
        bool fits = BeltChain.CanBuild(level, first, aimed);
        for (float at = 0.0f; at < length; at += DotSpacing)
            if (level.Random.NextInt(LineInterval) == 0)
                ShowDot(level, first.X + 0.5 + step.X * at, first.Y + 0.5 + step.Y * at, first.Z + 0.5 + step.Z * at,
                    fits);
    }

    private static BlockPos Flatten(DirectionAxis axis, BlockPos offset)
    {
        return offset - new BlockPos(axis == DirectionAxis.X ? offset.X : 0, axis == DirectionAxis.Y ? offset.Y : 0,
            axis == DirectionAxis.Z ? offset.Z : 0);
    }

    private static BlockPos FindStep(DirectionAxis axis, BlockPos offset)
    {
        double length = Math.Sqrt(offset.X * offset.X + offset.Y * offset.Y + offset.Z * offset.Z);
        BlockPos best = BlockPos.Zero;
        double closest = double.MaxValue;
        for (int x = -1; x <= 1; x++)
        for (int y = -1; y <= 1; y++)
        for (int z = -1; z <= 1; z++)
        {
            var step = new BlockPos(x, y, z);
            if (!BeltChain.IsStraight(axis, step))
                continue;
            double distance = step.DistSqr(offset.X / length, offset.Y / length, offset.Z / length);
            if (distance >= closest)
                continue;
            closest = distance;
            best = step;
        }

        return best;
    }

    private static double Scatter(Level level) => (level.Random.NextFloat() - 0.5f) * 2.0f * IdleSpread;

    private static void ShowDot(Level level, double x, double y, double z, bool fits)
    {
        level.AddParticle(ParticleType.ParticleRedDust, x, y, z, fits ? Weak : Strong, fits ? Strong : Weak, Blue,
            Array.Empty<int>());
    }
}
