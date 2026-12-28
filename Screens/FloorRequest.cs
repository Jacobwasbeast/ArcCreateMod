using ArcCreate.Decoration.Doors;
using ConsolesForever.Core;

namespace ArcCreate.Screens;

internal sealed record FloorRequest(BlockPos Pos, string ShortName, string LongName, DoorControl Doors);
