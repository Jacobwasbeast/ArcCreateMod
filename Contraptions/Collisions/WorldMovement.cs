using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Contraptions.Collisions;

internal static class WorldMovement
{
    internal static Vector3d Limit(Entity entity, Vector3d motion)
    {
        if (motion == Vector3d.Zero)
            return motion;
        AABB box = entity.BoundingBox;
        double step = entity.MaxUpStep;
        AABB reach = box.Expand(motion.X, motion.Y, motion.Z);
        List<AABB> obstacles = entity.Level.GetCollisionAABBs(entity, step > 0.0 ? reach.Expand(0.0, step, 0.0) : reach,
            false, false, false);
        Vector3d allowed = Clip(box, motion, obstacles);
        bool isBlocked = allowed.X != motion.X || allowed.Z != motion.Z;
        if (step <= 0.0 || !isBlocked || motion.Y >= 0.0 || allowed.Y == motion.Y)
            return allowed;
        Vector3d stepped = Clip(box, new Vector3d(motion.X, step, motion.Z), obstacles);
        if (Across(stepped) <= Across(allowed))
            return allowed;
        return stepped + Clip(box.Move(stepped.X, stepped.Y, stepped.Z),
            new Vector3d(0.0, motion.Y - stepped.Y, 0.0), obstacles);
    }

    private static Vector3d Clip(AABB box, Vector3d motion, List<AABB> obstacles)
    {
        double y = motion.Y;
        foreach (AABB obstacle in obstacles)
            y = obstacle.ClipYCollide(box, y);
        box = box.Move(0.0, y, 0.0);
        bool zFirst = System.Math.Abs(motion.X) < System.Math.Abs(motion.Z);
        double z = zFirst ? ClipZ(ref box, motion.Z, obstacles) : 0.0;
        double x = motion.X;
        foreach (AABB obstacle in obstacles)
            x = obstacle.ClipXCollide(box, x);
        box = box.Move(x, 0.0, 0.0);
        if (!zFirst)
            z = ClipZ(ref box, motion.Z, obstacles);
        return new Vector3d(x, y, z);
    }

    private static double ClipZ(ref AABB box, double z, List<AABB> obstacles)
    {
        foreach (AABB obstacle in obstacles)
            z = obstacle.ClipZCollide(box, z);
        box = box.Move(0.0, 0.0, z);
        return z;
    }

    private static double Across(Vector3d motion) => motion.X * motion.X + motion.Z * motion.Z;
}
