using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping.Brushes;

internal sealed class CuboidBrush : Brush
{
    private const int Largest = 32;

    internal CuboidBrush() : base("cuboid", "width", "height", "length")
    {
    }

    internal override int GetSmallest(int index) => 1;

    internal override int GetLargest(int index) => Largest;

    internal override BlockPos GetOffset(BlockPos size, Direction face, ShaperPlacement placement)
    {
        if (placement == ShaperPlacement.Merged)
            return BlockPos.Zero;
        bool isAttached = placement == ShaperPlacement.Attached;
        int extra = !isAttached ? 0 : face.AxisDirection == AxisDirection.Negative ? 2 : 1;
        int depth = AxisMath.Along(face.Axis, size);
        if (depth != 0)
            depth += extra;
        return BlockPos.Zero.Relative(face, depth / 2 * (isAttached ? 1 : -1));
    }

    internal override void AddPositions(Level level, BlockPos target, Direction face, BlockPos size, ShaperTool tool,
        List<BlockPos> positions)
    {
        for (int z = (size.Z - 1) / -2; z <= size.Z / 2; z++)
            for (int y = (size.Y - 1) / -2; y <= size.Y / 2; y++)
                for (int x = (size.X - 1) / -2; x <= size.X / 2; x++)
                    positions.Add(target.Offset(x, y, z));
    }
}
