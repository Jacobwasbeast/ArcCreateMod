using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IStrippable
{
    void Strip(Level level, BlockPos pos, BlockState state);
}
