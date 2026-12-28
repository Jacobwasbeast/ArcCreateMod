using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors.Packages;

internal readonly record struct ChainPort(float Position, BlockPos? Link, string Address);
