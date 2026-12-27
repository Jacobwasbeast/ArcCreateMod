using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Copper;

internal sealed class WeatheringSlabBlock : SlabBlock, IWeathering
{
    internal WeatheringSlabBlock(Block full, CopperStage stage) : base(full.Material, full.MaterialColor,
        LegacyFamily.None, 0)
    {
        Stage = stage;
    }

    internal WeatheringSlabBlock(WeatheringSlabBlock half) : base(half, null)
    {
        Stage = half.Stage;
    }

    public CopperStage Stage { get; }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        CopperAging.Tick(level, pos, state, Stage, random);
    }
}
