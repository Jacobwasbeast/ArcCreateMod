using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IStrippable
{
    bool Strip(Level level, BlockPos pos, BlockState state, Player player, float hitX, float hitY, float hitZ);
}
