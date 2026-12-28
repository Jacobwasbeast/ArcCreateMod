using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Redstone;

internal interface IDustFixture
{
    bool ConnectsToDust(BlockState state, Direction direction);
}
