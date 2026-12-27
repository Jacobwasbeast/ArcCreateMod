using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Materials;

public sealed class ExperienceBlock : Block
{
    private const int SparkleChance = 5;
    private const float Reach = 0.55f;
    private const double Drift = 0.005;

    public ExperienceBlock() : base(ConsolesForever.Blocks.Material.Metal)
    {
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (random.NextInt(SparkleChance) != 0)
            return;
        level.AddParticle(ParticleType.ParticleEndRod, pos.X + Around(random), pos.Y + Around(random),
            pos.Z + Around(random), random.NextGaussian() * Drift, random.NextGaussian() * Drift,
            random.NextGaussian() * Drift, System.Array.Empty<int>());
    }

    private static double Around(Random random) => 0.5 + (random.NextFloat() * 2.0f - 1.0f) * Reach;
}
