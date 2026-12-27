using ConsolesForever.Core;

namespace ArcCreate.Rollers;

internal readonly record struct RoadCell(BlockPos Pos, bool HasSlab)
{
    private const int HighestCleared = 2;

    internal int HighestObstacle => HasSlab ? HighestCleared + 1 : HighestCleared;
}
