using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Relays.Encased;

public interface IEncased : IStrippable
{
    BlockState GetEncased(Level level, BlockPos pos, BlockState bare);
}
