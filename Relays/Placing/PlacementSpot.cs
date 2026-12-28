using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Relays.Placing;

internal readonly record struct PlacementSpot(BlockPos Pos, BlockState State);
