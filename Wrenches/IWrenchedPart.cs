using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public interface IWrenchedPart
{
    bool Adjust(Player player, Level level, BlockPos pos, BlockState state, Direction side, float hitX, float hitY,
        float hitZ);
}
