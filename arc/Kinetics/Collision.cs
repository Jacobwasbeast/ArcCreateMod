using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

internal static class Collision
{
    internal static bool Exists(Level level, BlockPos pos) => Find(level, pos).Count > 0;

    internal static List<AABB> Find(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        var boxes = new List<AABB>();
        state.GetBlock().AddCollisionAABBs(state, level, pos,
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0), boxes, null, false);
        return boxes;
    }
}
