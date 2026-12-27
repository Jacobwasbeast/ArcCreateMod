using System;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Glue;

internal static class GlueEffects
{
    private const float SoundRange = 16.0f;
    private const float FullTurn = MathF.PI * 2.0f;
    private const float ParticleSpeed = 1.0f / 16.0f;
    private const float HalfBlock = 0.5f;
    private const int FaceParticles = 40;
    private const int SpotParticles = 15;
    private const float SpotReach = 0.18f;
    private const float SpotSpread = 0.35f;

    internal static void PlaySlime(Level level, BlockPos pos, float volume, float pitch)
    {
        level.PlaySound(null, pos, SoundEvents.SlimePlace, SoundSource.Blocks, volume, pitch, SoundRange);
    }

    internal static void CoverEdges(SuperGlueEntity glue)
    {
        BlockPos from = glue.From;
        BlockPos size = glue.To - from;
        int sizeX = size.X + 1;
        int sizeY = size.Y + 1;
        int sizeZ = size.Z + 1;
        for (int corner = 0; corner < 4; corner++)
        {
            int first = corner & 1;
            int second = corner >> 1;
            for (int i = 0; i <= sizeX * 2; i++)
                Drip(glue.Level, from.X + i / 2.0, from.Y + first * sizeY, from.Z + second * sizeZ);
            for (int i = 0; i <= sizeY * 2; i++)
                Drip(glue.Level, from.X + first * sizeX, from.Y + i / 2.0, from.Z + second * sizeZ);
            for (int i = 0; i <= sizeZ * 2; i++)
                Drip(glue.Level, from.X + first * sizeX, from.Y + second * sizeY, from.Z + i / 2.0);
        }
    }

    internal static void CoverFace(Level level, BlockPos pos, Direction side, bool coversBlock)
    {
        int[] item = { Item.GetId(Items.SlimeBall), 0 };
        float reach = coversBlock ? 1.0f : SpotReach + SpotSpread * level.Random.NextFloat();
        for (int i = coversBlock ? FaceParticles : SpotParticles; i > 0; i--)
        {
            float angle = level.Random.NextFloat() * FullTurn;
            float first = MathF.Cos(angle);
            float second = MathF.Sin(angle);
            float x = side.Axis == DirectionAxis.X ? 0.0f : first;
            float y = side.Axis == DirectionAxis.Y ? 0.0f : side.Axis == DirectionAxis.X ? first : second;
            float z = side.Axis == DirectionAxis.Z ? 0.0f : second;
            level.AddParticle(ParticleType.ParticleIconCrack,
                pos.X + 0.5 + side.StepX * HalfBlock + Clamp(x * reach),
                pos.Y + 0.5 + side.StepY * HalfBlock + Clamp(y * reach),
                pos.Z + 0.5 + side.StepZ * HalfBlock + Clamp(z * reach), x * ParticleSpeed,
                y * ParticleSpeed, z * ParticleSpeed, item);
        }
    }

    private static float Clamp(float offset) => Math.Clamp(offset, -HalfBlock, HalfBlock);

    private static void Drip(Level level, double x, double y, double z)
    {
        level.SendParticles(ParticleType.ParticleSlime, x, y, z, 1, 0.0, 0.0, 0.0, 0.0, Array.Empty<int>());
    }
}
