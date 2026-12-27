using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Worlds;

internal static class Sight
{
    internal static bool Reaches(Level level, Vec3 from, BlockPos pos)
    {
        HitResult hit = level.Clip(from, Vec3.NewTemp(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5), false, true, false,
            false, null, false);
        return hit == null || pos.Equals(hit.AsBlockPos);
    }
}
