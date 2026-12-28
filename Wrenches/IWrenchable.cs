using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IWrenchable
{
    bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player);
}
