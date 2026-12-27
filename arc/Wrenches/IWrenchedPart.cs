using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IWrenchedPart
{
    bool Adjust(Level level, BlockPos pos, BlockState state, Direction side, float hitX, float hitY, float hitZ);
}
