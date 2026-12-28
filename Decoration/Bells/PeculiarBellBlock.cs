using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Bells;

public sealed class PeculiarBellBlock : TollingBellBlock
{
    private const float Volume = 2.0f;
    private const float Pitch = 0.94f;
    private const float SoundRange = 16.0f;
    private const int FewestFlames = 15;
    private const int FlameSpread = 10;
    private const double SlowestFlame = 0.1;
    private const double FlameSpeedSpread = 0.1;
    private const double LowestSlope = -0.5;
    private const double SlopeSpread = 1.5;

    public PeculiarBellBlock() : base(Volume, Pitch)
    {
    }

    protected override SoundEvent TollSound => SoundEvents.BellBlock;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateBells.PeculiarType.Instantiate();

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        Haunt(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        BlockState updated = level.GetBlockState(pos);
        if (updated.GetBlock() == this)
            Haunt(level, pos, updated);
    }

    private static void Haunt(Level level, BlockPos pos, BlockState state)
    {
        Block below = level.GetBlockState(pos.Below()).GetBlock();
        if (level.IsClientSide || below != Blocks.SoulFire && below != Blocks.SoulCampfire)
            return;
        level.SetBlock(pos, CreateBells.Haunted.CopyPlace(state), UpdateAll, false);
        level.PlaySound(null, pos, CreateBells.ConvertSound, SoundSource.Blocks, 1.0f, 1.0f, SoundRange);
        for (int left = FewestFlames + level.Random.NextInt(FlameSpread); left > 0; left--)
            ShowFlame(level, pos, level.Random);
    }

    private static void ShowFlame(Level level, BlockPos pos, Random random)
    {
        double angle = random.NextDouble() * Math.Tau;
        double slope = (LowestSlope + random.NextDouble() * SlopeSpread) * Math.PI / 2.0;
        double speed = SlowestFlame + random.NextDouble() * FlameSpeedSpread;
        level.SendParticles(ParticleType.ParticleSoulFireFlame, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, 0,
            Math.Cos(angle) * Math.Cos(slope), Math.Sin(slope), Math.Sin(angle) * Math.Cos(slope), speed,
            Array.Empty<int>());
    }
}
