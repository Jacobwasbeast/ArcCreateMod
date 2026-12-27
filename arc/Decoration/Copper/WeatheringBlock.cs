using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Copper;

internal sealed class WeatheringBlock : Block, IWeathering
{
    internal WeatheringBlock(CopperStage stage) : base(Material.Metal)
    {
        Stage = stage;
    }

    public CopperStage Stage { get; }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        CopperAging.Tick(level, pos, state, Stage, random);
    }
}
