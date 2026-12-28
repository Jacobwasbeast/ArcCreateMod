using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping.Brushes;

internal sealed class SphereBrush : Brush
{
    private const int Largest = 10;
    private const float Rounding = 0.5f;

    internal SphereBrush() : base("sphere", "radius")
    {
    }

    internal override int GetSmallest(int index) => 0;

    internal override int GetLargest(int index) => Largest;

    internal override BlockPos GetOffset(BlockPos size, Direction face, ShaperPlacement placement)
    {
        if (placement == ShaperPlacement.Merged)
            return BlockPos.Zero;
        return BlockPos.Zero.Relative(face, placement == ShaperPlacement.Attached ? size.X + 1 : -size.X);
    }

    internal override void AddPositions(Level level, BlockPos target, Direction face, BlockPos size, ShaperTool tool,
        List<BlockPos> positions)
    {
        int reach = size.X + 1;
        float limit = size.X + Rounding;
        for (int z = -reach; z <= reach; z++)
            for (int y = -reach; y <= reach; y++)
                for (int x = -reach; x <= reach; x++)
                    if (x * x + y * y + z * z < limit * limit)
                        positions.Add(target.Offset(x, y, z));
    }
}
