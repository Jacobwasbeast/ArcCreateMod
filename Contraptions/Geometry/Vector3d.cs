using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcCreate.Contraptions.Geometry;

public readonly record struct Vector3d(double X, double Y, double Z)
{
    private const double DegreesToRadians = System.Math.PI / 180.0;

    public static Vector3d Zero => default;
    public static Vector3d Half => new(0.5, 0.5, 0.5);
    public double LengthSquared => X * X + Y * Y + Z * Z;
    public double Length => System.Math.Sqrt(LengthSquared);

    public static Vector3d operator +(Vector3d a, Vector3d b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    public static Vector3d operator -(Vector3d a, Vector3d b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public static Vector3d operator *(Vector3d a, double factor) => new(a.X * factor, a.Y * factor, a.Z * factor);

    public static Vector3d CornerOf(BlockPos pos) => new(pos.X, pos.Y, pos.Z);

    public static Vector3d CentreOf(BlockPos pos) => new(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5);

    public static Vector3d StepOf(Direction direction) => new(direction.StepX, direction.StepY, direction.StepZ);

    public BlockPos ToBlockPos() => new(Mth.Floor(X), Mth.Floor(Y), Mth.Floor(Z));

    public Direction GetNearest()
    {
        double x = System.Math.Abs(X);
        double y = System.Math.Abs(Y);
        double z = System.Math.Abs(Z);
        if (y > x && y > z)
            return Y > 0.0 ? Direction.UP : Direction.Down;
        if (x > z)
            return X > 0.0 ? Direction.East : Direction.West;
        return Z > 0.0 ? Direction.South : Direction.North;
    }

    public double Dot(Vector3d other) => X * other.X + Y * other.Y + Z * other.Z;

    public Vector3d Cross(Vector3d other)
    {
        return new Vector3d(Y * other.Z - Z * other.Y, Z * other.X - X * other.Z, X * other.Y - Y * other.X);
    }

    public Vector3d Normalize()
    {
        double length = Length;
        return length < 1.0E-4 ? Zero : this * (1.0 / length);
    }

    public Vector3d Rotate(double degrees, DirectionAxis axis)
    {
        if (degrees == 0.0 || axis == null)
            return this;
        double sin = System.Math.Sin(degrees * DegreesToRadians);
        double cos = System.Math.Cos(degrees * DegreesToRadians);
        if (axis == DirectionAxis.X)
            return new Vector3d(X, Y * cos - Z * sin, Z * cos + Y * sin);
        return axis == DirectionAxis.Y
            ? new Vector3d(X * cos + Z * sin, Y, Z * cos - X * sin)
            : new Vector3d(X * cos - Y * sin, Y * cos + X * sin, Z);
    }

    public Vector3d RotateAroundCentre(double degrees, DirectionAxis axis)
    {
        return (this - Half).Rotate(degrees, axis) + Half;
    }
}
