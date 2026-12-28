using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Goggles.Info;

internal interface IInfoBlock
{
    void AddGoggleInfo(Level level, BlockPos pos, BlockState state, InfoText text);
}
