using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Contraptions.Collisions;

internal sealed class ContinuousCollider
{
    private const double Margin = 0.5;
    private const double HorizontalOvershoot = 129.0 / 128.0;

    private readonly ColliderList _near = new();

    internal CollisionResponse Collide(ColliderList colliders, Vector3d centre, Vector3d extents, Matrix3d rotation,
        Vector3d motion, double stepHeight, bool pushesSideways)
    {
        Vector3d row0 = Absolute(rotation.Row0);
        Vector3d row1 = Absolute(rotation.Row1);
        Vector3d row2 = Absolute(rotation.Row2);
        FindNear(colliders, centre + motion, new Vector3d(Sum(row0) * extents.X + Margin,
            Sum(row1) * extents.Y + Margin, Sum(row2) * extents.Z + Margin));
        if (_near.Count == 0)
            return new CollisionResponse(false, Vector3d.Zero, Vector3d.Zero, Vector3d.Zero, 1.0);
        var worldReach = new Vector3d(row0.Dot(extents), row1.Dot(extents), row2.Dot(extents));
        Vector3d ownMotion = rotation.TransformTransposed(motion);
        Vector3d push = Vector3d.Zero;
        Vector3d location = Vector3d.Zero;
        Vector3d normal = Vector3d.Zero;
        bool onSurface = false;
        double time = 1.0;
        for (int pass = pushesSideways ? 0 : 1; pass < 2; pass++)
        {
            bool vertical = pass == 1;
            for (int i = 0; i < _near.Count; i++)
            {
                (Vector3d boxCentre, Vector3d boxExtents) = _near[i];
                Vector3d offset = centre + push - boxCentre;
                var separation = new Separation(rotation.Column1);
                if (separation.IsApart(new Vector3d(1.0, 0.0, 0.0), offset.X, boxExtents.X, worldReach.X, motion.X,
                        true) ||
                    separation.IsApart(new Vector3d(0.0, 1.0, 0.0), offset.Y, boxExtents.Y, worldReach.Y, motion.Y,
                        true) ||
                    separation.IsApart(new Vector3d(0.0, 0.0, 1.0), offset.Z, boxExtents.Z, worldReach.Z, motion.Z,
                        true))
                    continue;
                Vector3d ownOffset = rotation.TransformTransposed(offset);
                Vector3d boxReach = row0 * boxExtents.X + row1 * boxExtents.Y + row2 * boxExtents.Z;
                if (separation.IsApart(rotation.Column0, ownOffset.X, boxReach.X, extents.X, ownMotion.X, false) ||
                    separation.IsApart(rotation.Column1, ownOffset.Y, boxReach.Y, extents.Y, ownMotion.Y, false) ||
                    separation.IsApart(rotation.Column2, ownOffset.Z, boxReach.Z, extents.Z, ownMotion.Z, false))
                    continue;
                onSurface |= vertical;
                double impact = separation.TimeOfImpact;
                bool isUpcoming = impact > 0.0 && impact < 1.0;
                if (!isUpcoming && separation.IsOverlapping)
                {
                    push += separation.StepDistance <= stepHeight ? separation.StepResponse : separation.Response;
                    impact = 0.0;
                }

                if (impact >= 0.0 && time > impact)
                {
                    normal = separation.Normal;
                    location = separation.Location;
                }

                if (isUpcoming && time > impact)
                    time = impact;
            }

            if (vertical || push.Y == 0.0 && time == 1.0)
                break;
            push = new Vector3d(push.X * HorizontalOvershoot, push.Y, push.Z * HorizontalOvershoot);
        }

        return new CollisionResponse(onSurface, push, normal, location, time);
    }

    private void FindNear(ColliderList colliders, Vector3d centre, Vector3d reach)
    {
        _near.Clear();
        for (int i = 0; i < colliders.Count; i++)
        {
            ref readonly (Vector3d Centre, Vector3d Extents) box = ref colliders[i];
            if (System.Math.Abs(centre.X - box.Centre.X) <= box.Extents.X + reach.X &&
                System.Math.Abs(centre.Y - box.Centre.Y) <= box.Extents.Y + reach.Y &&
                System.Math.Abs(centre.Z - box.Centre.Z) <= box.Extents.Z + reach.Z)
                _near.Add(box.Centre, box.Extents);
        }
    }

    private static Vector3d Absolute(Vector3d vector)
    {
        return new Vector3d(System.Math.Abs(vector.X), System.Math.Abs(vector.Y), System.Math.Abs(vector.Z));
    }

    private static double Sum(Vector3d vector) => vector.X + vector.Y + vector.Z;
}
