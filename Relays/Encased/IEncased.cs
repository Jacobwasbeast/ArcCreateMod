using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Relays.Encased;

public interface IEncased
{
    BlockState GetEncased(Level level, BlockPos pos, BlockState bare);
}
