using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Contraptions.Collisions;

internal readonly record struct CollisionResponse(bool IsOnSurface, Vector3d Push, Vector3d Normal, Vector3d Location,
    double Time);
