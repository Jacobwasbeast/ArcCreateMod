using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping.Brushes;

internal sealed class CylinderBrush : Brush
{
    private const int Largest = 8;
    private const float Rounding = 0.42f;

    internal CylinderBrush() : base("cylinder", "radius", "height")
    {
    }

    internal override int GetSmallest(int index) => index;

    internal override int GetLargest(int index) => Largest;

    internal override BlockPos GetOffset(BlockPos size, Direction face, ShaperPlacement placement)
    {
        if (placement == ShaperPlacement.Merged)
            return BlockPos.Zero;
        bool isAttached = placement == ShaperPlacement.Attached;
        bool isNegative = face.AxisDirection == AxisDirection.Negative;
        int radius = isAttached ? size.X + 1 : size.X;
        int extra = isAttached ? isNegative ? 1 : 2 : isNegative ? 0 : -1;
        int height = (size.Y + (size.Y == 0 ? 0 : extra)) / 2;
        int depth = face.Axis == DirectionAxis.Y ? height : radius;
        return BlockPos.Zero.Relative(face, isAttached ? depth : -depth);
    }

    internal override void AddPositions(Level level, BlockPos target, Direction face, BlockPos size, ShaperTool tool,
        List<BlockPos> positions)
    {
        int reach = size.X + 1;
        float limit = size.X + Rounding;
        for (int layer = 0; layer < size.Y; layer++)
            for (int z = -reach; z <= reach; z++)
                for (int x = -reach; x <= reach; x++)
                    if (x * x + z * z < limit * limit)
                        positions.Add(target.Offset(x, layer - size.Y / 2, z));
    }
}
