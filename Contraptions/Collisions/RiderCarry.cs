using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Entities;

namespace ArcCreate.Contraptions.Collisions;

internal readonly record struct RiderCarry(Vector3d Motion, bool IsDone)
{
    internal static RiderCarry Find(IReadOnlyList<ContraptionEntity> loaded, ContraptionEntity except, Entity entity)
    {
        RiderCarry found = default;
        for (int i = 0; i < loaded.Count; i++)
        {
            ContraptionEntity carrier = loaded[i];
            if (carrier == except || !carrier.IsCarrying(entity))
                continue;
            Vector3d motion = carrier.GetMotionAt(new Vector3d(entity.X, entity.Y, entity.Z)) with { Y = 0.0 };
            if (carrier.HasCarried(entity))
                return new RiderCarry(motion, true);
            found = new RiderCarry(motion, false);
        }

        return found;
    }
}
