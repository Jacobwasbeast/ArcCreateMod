using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;

namespace ArcCreate.Trains.Aiming;

internal sealed class CurveHit
{
    internal CurveHit(JointTrackBlockEntity joint, Curve curve, int segment, TiltedBox box, Vector3d location)
    {
        Joint = joint;
        Curve = curve;
        Segment = segment;
        Box = box;
        Location = location;
    }

    internal JointTrackBlockEntity Joint { get; }
    internal Curve Curve { get; }
    internal int Segment { get; }
    internal TiltedBox Box { get; }
    internal Vector3d Location { get; }
}
