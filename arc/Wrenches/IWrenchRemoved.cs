using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IWrenchRemoved : IWrenchable
{
    void OnWrenchRemoval(Level level, BlockPos pos, Player player);
}
