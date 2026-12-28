using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IWrenchTarget : IWrenchable
{
    BlockPos GetWrenched(Level level, BlockPos pos, BlockState state);
}
