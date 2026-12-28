using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;

namespace ArcCreate.Rails;

internal interface ICartRail
{
    bool KeepsShape { get; }

    void OnCartPassed(Level level, BlockPos pos, BlockState state, Minecart cart);
}
