using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IStrippable
{
    bool Strip(Level level, BlockPos pos, BlockState state, float hitY);
}
