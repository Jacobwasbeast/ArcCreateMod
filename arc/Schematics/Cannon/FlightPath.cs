using System;
using ConsolesForever.Core;

namespace ArcCreate.Schematics.Cannon;

internal readonly struct FlightPath
{
    private const double HeightPerBlock = 0.6;
    private const double BarrelLength = 2.0;

    private readonly double _x;
    private readonly double _z;
    private readonly double _climb;
    private readonly double _height;

    internal FlightPath(BlockPos cannon, BlockPos target)
    {
        double x = target.X - cannon.X;
        double y = target.Y - cannon.Y - 1.0;
        double z = target.Z - cannon.Z;
        _height = Math.Sqrt(x * x + y * y + z * z) * HeightPerBlock + y;
        double rise = y + _height;
        double scale = BarrelLength / Math.Max(Math.Sqrt(x * x + rise * rise + z * z), 1.0);
        Muzzle = new Vec3(cannon.X + 0.5 + x * scale, cannon.Y + 1.5 + rise * scale, cannon.Z + 0.5 + z * scale);
        _x = x - x * scale;
        _climb = y - rise * scale;
        _z = z - z * scale;
    }

    internal Vec3 Muzzle { get; }

    internal Vec3 GetPoint(double progress)
    {
        double lift = 2.0 * (1.0 - progress) * progress * _height + progress * progress * _climb;
        return new Vec3(Muzzle.X + _x * progress, Muzzle.Y + lift, Muzzle.Z + _z * progress);
    }
}
