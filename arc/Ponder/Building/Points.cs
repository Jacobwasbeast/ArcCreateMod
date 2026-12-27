using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal static class Points
{
    internal static Vector3d At(double x, double y, double z) => new(x, y, z);

    internal static Vector3d CenterOf(int x, int y, int z) => new(x + 0.5, y + 0.5, z + 0.5);

    internal static Vector3d CenterOf(BlockPos pos) => CenterOf(pos.X, pos.Y, pos.Z);

    internal static Vector3d TopOf(int x, int y, int z) => BlockSurface(new BlockPos(x, y, z), Direction.UP);

    internal static Vector3d TopOf(BlockPos pos) => BlockSurface(pos, Direction.UP);

    internal static Vector3d BlockSurface(BlockPos pos, Direction face) => BlockSurface(pos, face, 0.0);

    internal static Vector3d BlockSurface(BlockPos pos, Direction face, double margin)
    {
        double reach = 0.5 + margin;
        return new Vector3d(pos.X + 0.5 + face.StepX * reach, pos.Y + 0.5 + face.StepY * reach,
            pos.Z + 0.5 + face.StepZ * reach);
    }
}
