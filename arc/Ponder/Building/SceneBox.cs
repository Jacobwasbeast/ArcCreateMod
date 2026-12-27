using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Ponder.Building;

internal readonly record struct SceneBox(Vector3d From, Vector3d To)
{
    internal Vector3d Centre => (From + To) * 0.5;

    internal static SceneBox Between(double x, double y, double z, double otherX, double otherY, double otherZ)
    {
        return new SceneBox(new Vector3d(Math.Min(x, otherX), Math.Min(y, otherY), Math.Min(z, otherZ)),
            new Vector3d(Math.Max(x, otherX), Math.Max(y, otherY), Math.Max(z, otherZ)));
    }

    internal static SceneBox Of(BlockPos pos) => Between(pos.X, pos.Y, pos.Z, pos.X + 1, pos.Y + 1, pos.Z + 1);

    internal static SceneBox At(Vector3d point) => new(point, point);

    internal SceneBox Move(double x, double y, double z) => Move(new Vector3d(x, y, z));

    internal SceneBox Move(Vector3d offset) => new(From + offset, To + offset);

    internal SceneBox Inflate(double x, double y, double z)
    {
        var reach = new Vector3d(x, y, z);
        return new SceneBox(From - reach, To + reach);
    }

    internal SceneBox Inflate(double reach) => Inflate(reach, reach, reach);

    internal SceneBox Deflate(double reach) => Inflate(-reach);

    internal SceneBox Deflate(double x, double y, double z) => Inflate(-x, -y, -z);

    internal SceneBox Contract(double x, double y, double z)
    {
        return Between(From.X - Math.Min(x, 0.0), From.Y - Math.Min(y, 0.0), From.Z - Math.Min(z, 0.0),
            To.X - Math.Max(x, 0.0), To.Y - Math.Max(y, 0.0), To.Z - Math.Max(z, 0.0));
    }

    internal SceneBox ExpandTowards(double x, double y, double z)
    {
        return Between(From.X + Math.Min(x, 0.0), From.Y + Math.Min(y, 0.0), From.Z + Math.Min(z, 0.0),
            To.X + Math.Max(x, 0.0), To.Y + Math.Max(y, 0.0), To.Z + Math.Max(z, 0.0));
    }
}
