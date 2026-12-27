using ArcCreate.Settings;
using ConsolesForever.Core;

namespace ArcCreate.Screens;

internal sealed record NumberRequest(BlockPos Pos, NumberRange Range, int Value, bool HasGroup);
