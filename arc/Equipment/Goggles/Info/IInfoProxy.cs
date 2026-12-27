using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Goggles.Info;

internal interface IInfoProxy
{
    BlockPos FindInfoSource(LevelSource level, BlockPos pos, BlockState state);
}
