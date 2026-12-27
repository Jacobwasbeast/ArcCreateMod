using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcCreate.Trains.Graph;

internal readonly record struct TrackNodeLocation(int X, int Y, int Z, int Lift, int Dimension)
{
    private const double PixelsPerBlock = 16.0;
    private const double Beside = 1.0 / 8.0;

    internal Vector3d Position => Base + new Vector3d(0.0, Lift / PixelsPerBlock, 0.0);

    private Vector3d Base => new(X / 2.0, Y / 2.0, Z / 2.0);

    internal static TrackNodeLocation At(Vector3d point, int dimension, int lift = 0)
    {
        return new TrackNodeLocation(Round(point.X * 2.0), Mth.Floor(point.Y) * 2, Round(point.Z * 2.0), lift,
            dimension);
    }

    internal static Vector3d Snap(Vector3d point) => At(point, 0).Position;

    internal static bool IsAbove(Vector3d first, Vector3d second)
    {
        return Round(first.X * 2.0) == Round(second.X * 2.0) && Round(first.Z * 2.0) == Round(second.Z * 2.0);
    }

    internal IEnumerable<BlockPos> FindAdjacent()
    {
        var found = new HashSet<BlockPos>();
        for (int corner = 0; corner < 8; corner++)
            found.Add((Base + new Vector3d((corner & 1) == 0 ? -Beside : Beside, (corner & 2) == 0 ? -Beside : Beside,
                (corner & 4) == 0 ? -Beside : Beside)).ToBlockPos());
        return found;
    }

    private static int Round(double value) => (int)Math.Floor(value + 0.5);
}
