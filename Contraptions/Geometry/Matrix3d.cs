using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Geometry;

internal readonly struct Matrix3d
{
    private readonly Vector3d _row0;
    private readonly Vector3d _row1;
    private readonly Vector3d _row2;

    private Matrix3d(Vector3d row0, Vector3d row1, Vector3d row2)
    {
        _row0 = row0;
        _row1 = row1;
        _row2 = row2;
    }

    internal static Matrix3d Identity => new(new Vector3d(1.0, 0.0, 0.0), new Vector3d(0.0, 1.0, 0.0),
        new Vector3d(0.0, 0.0, 1.0));

    internal Vector3d Row0 => _row0;
    internal Vector3d Row1 => _row1;
    internal Vector3d Row2 => _row2;
    internal Vector3d Column0 => new(_row0.X, _row1.X, _row2.X);
    internal Vector3d Column1 => new(_row0.Y, _row1.Y, _row2.Y);
    internal Vector3d Column2 => new(_row0.Z, _row1.Z, _row2.Z);

    internal static Matrix3d Rotation(double degrees, DirectionAxis axis)
    {
        return FromColumns(new Vector3d(1.0, 0.0, 0.0).Rotate(degrees, axis),
            new Vector3d(0.0, 1.0, 0.0).Rotate(degrees, axis), new Vector3d(0.0, 0.0, 1.0).Rotate(degrees, axis));
    }

    internal Matrix3d Multiply(Matrix3d other)
    {
        return FromColumns(Transform(other.Column0), Transform(other.Column1), Transform(other.Column2));
    }

    internal Vector3d Transform(Vector3d vector)
    {
        return new Vector3d(_row0.Dot(vector), _row1.Dot(vector), _row2.Dot(vector));
    }

    internal Vector3d TransformTransposed(Vector3d vector)
    {
        return new Vector3d(Column0.Dot(vector), Column1.Dot(vector), Column2.Dot(vector));
    }

    private static Matrix3d FromColumns(Vector3d a, Vector3d b, Vector3d c)
    {
        return new Matrix3d(new Vector3d(a.X, b.X, c.X), new Vector3d(a.Y, b.Y, c.Y), new Vector3d(a.Z, b.Z, c.Z));
    }
}
