using System;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal sealed class SelectionTools
{
    private readonly BlockPos _size;

    internal SelectionTools(BlockPos size)
    {
        _size = size;
    }

    internal Selection Everywhere() => LayersFrom(0);

    internal Selection Position(int x, int y, int z) => Selection.At(new BlockPos(x, y, z));

    internal Selection Position(BlockPos pos) => Selection.At(pos);

    internal Selection FromTo(int x, int y, int z, int otherX, int otherY, int otherZ)
    {
        return Selection.Between(new BlockPos(x, y, z), new BlockPos(otherX, otherY, otherZ));
    }

    internal Selection FromTo(BlockPos first, BlockPos second) => Selection.Between(first, second);

    internal Selection Column(int x, int z) => FromTo(x, 1, z, x, 1 + _size.Y, z);

    internal Selection Layer(int y) => Layers(y, 1);

    internal Selection LayersFrom(int y) => Layers(y, _size.Y);

    internal Selection Layers(int y, int height)
    {
        return FromTo(0, y, 0, _size.X - 1, y + Math.Min(Math.Max(_size.Y - y, 1), height) - 1, _size.Z - 1);
    }

    internal Selection Cuboid(BlockPos origin, BlockPos size) => Selection.Between(origin, origin + size);
}
