using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Contraptions.Collisions;

internal struct Separation
{
    private const double Undefined = -1.0;
    private const double Epsilon = 1.0E-4;
    private const double LocationInset = 0.125;

    private readonly Vector3d _stepAxis;
    private double _entryTime;
    private double _exitTime;
    private double _smallest;

    internal Separation(Vector3d stepAxis)
    {
        _stepAxis = stepAxis;
        _entryTime = Undefined;
        _exitTime = double.MaxValue;
        _smallest = double.MaxValue;
        IsOverlapping = true;
        StepDistance = double.MaxValue;
        NormalDistance = double.MaxValue;
    }

    internal bool IsOverlapping { get; private set; }
    internal double StepDistance { get; private set; }
    internal double NormalDistance { get; private set; }
    internal Vector3d NormalAxis { get; private set; }
    internal Vector3d Axis { get; private set; }
    internal Vector3d Location { get; private set; }
    internal readonly double TimeOfImpact => _entryTime > _exitTime ? Undefined : _entryTime;
    internal readonly Vector3d StepResponse => _stepAxis * WithEpsilon(StepDistance);
    internal readonly Vector3d Response => Axis * WithEpsilon(_smallest);
    internal readonly Vector3d Normal => NormalAxis * WithEpsilon(NormalDistance);

    internal bool IsApart(Vector3d axis, double offset, double ownReach, double otherReach, double motion,
        bool isBlockAxis)
    {
        double gap = System.Math.Abs(offset) - (ownReach + otherReach);
        bool overlaps = gap <= 0.0;
        if (!overlaps && System.Math.Sign(motion) == System.Math.Sign(offset))
            return true;
        double side = System.Math.CopySign(1.0, offset);
        double distance = side * System.Math.Abs(gap);
        if (!overlaps)
        {
            IsOverlapping = false;
            double speed = System.Math.Abs(motion);
            if (System.Math.Abs(distance) > speed)
                return true;
            _entryTime = System.Math.Max(System.Math.Abs(distance) / speed, _entryTime);
            _exitTime = System.Math.Min((gap + System.Math.Abs(ownReach) + System.Math.Abs(otherReach)) / speed,
                _exitTime);
        }

        if (isBlockAxis && -gap <= System.Math.Abs(NormalDistance))
        {
            NormalAxis = axis;
            NormalDistance = distance;
        }

        if (overlaps)
            MeasureStep(axis, offset, ownReach + otherReach);
        if (-gap > System.Math.Abs(_smallest))
            return false;
        Axis = axis;
        _smallest = distance;
        Location = axis * (side * (isBlockAxis ? -ownReach : -otherReach) -
                           System.Math.Sign(distance) * LocationInset);
        return false;
    }

    private void MeasureStep(Vector3d axis, double offset, double reach)
    {
        double dot = _stepAxis.Dot(axis);
        if (dot == 0.0)
            return;
        double along = System.Math.Sign(dot) * offset - reach;
        Vector3d cross = axis.Cross(_stepAxis);
        double distance = -along;
        if (cross != Vector3d.Zero)
        {
            Vector3d separation = axis * along;
            Vector3d axisPlane = axis.Cross(cross);
            Vector3d stepPlane = _stepAxis.Cross(cross);
            distance = (separation - axisPlane * (separation.Dot(stepPlane) / axisPlane.Dot(stepPlane))).Length;
            if (distance == 0.0)
                return;
        }

        if (System.Math.Abs(StepDistance) > distance)
            StepDistance = distance;
    }

    private static double WithEpsilon(double distance) => distance + System.Math.Sign(distance) * Epsilon;
}
