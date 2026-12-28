using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Copper;

internal sealed class WeatheringStairBlock : StairBlock, IWeathering
{
    internal WeatheringStairBlock(BlockState full, CopperStage stage) : base(full)
    {
        Stage = stage;
    }

    public CopperStage Stage { get; }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        CopperAging.Tick(level, pos, state, Stage, random);
    }
}
