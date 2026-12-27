using ConsolesForever.Core;

namespace ArcCreate.Screens.Stock;

internal sealed record RequestOpening(BlockPos Pos, bool MayLock, bool IsLocked);
