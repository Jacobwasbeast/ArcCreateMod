using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Pipes;

internal interface IPipeBlock
{
    bool IsOpenAt(BlockState state, Direction side);

    bool LetsThrough(BlockState state);
}
