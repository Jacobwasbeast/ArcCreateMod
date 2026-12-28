using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Portals;

internal readonly record struct PortalExit(Level Level, BlockPos Pos, Direction Facing);
