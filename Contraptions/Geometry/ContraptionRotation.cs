using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Geometry;

internal readonly struct ContraptionRotation
{
    private ContraptionRotation(Matrix3d toLocal, bool isTilted, double yawOffset)
    {
        ToLocal = toLocal;
        IsTilted = isTilted;
        YawOffset = yawOffset;
    }

    internal Matrix3d ToLocal { get; }
    internal bool IsTilted { get; }
    internal double YawOffset { get; }

    internal static ContraptionRotation Around(DirectionAxis axis, double degrees)
    {
        return new ContraptionRotation(Matrix3d.Rotation(-degrees, axis),
            degrees != 0.0 && axis != null && axis != DirectionAxis.Y, 0.0);
    }

    internal static ContraptionRotation Compose(double x, double y, double z, double yawOffset)
    {
        Matrix3d matrix = Matrix3d.Rotation(-x, DirectionAxis.X).Multiply(Matrix3d.Rotation(-y, DirectionAxis.Y))
            .Multiply(Matrix3d.Rotation(-z, DirectionAxis.Z));
        return new ContraptionRotation(matrix, x != 0.0 || z != 0.0, yawOffset);
    }

    internal Vector3d TurnToLocal(Vector3d vector)
    {
        return ToLocal.Transform(vector.Rotate(-YawOffset, DirectionAxis.Y));
    }

    internal Vector3d TurnToWorld(Vector3d vector)
    {
        return ToLocal.TransformTransposed(vector).Rotate(YawOffset, DirectionAxis.Y);
    }
}
