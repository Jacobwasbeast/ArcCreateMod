using System;
using System.Collections.Generic;
using Arc.Api.Tags;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fans;

internal static class AirReach
{
    private const float Overlap = 1.0f / 32.0f;
    private const float Gap = -1.0f;

    private static readonly Tag<Block> s_transparent =
        TagRegistry.Block(new Identifier(CreateMod.Id, "fan_transparent"));

    private static readonly (double Across, double Up)[] s_rays =
    {
        (0.25, 0.25), (0.25, 0.75), (0.5, 0.5), (0.75, 0.25), (0.75, 0.75)
    };

    internal static float Measure(Level level, BlockPos start, Direction direction, float longest)
    {
        var boxes = new List<AABB>();
        for (int i = 0; i < longest; i++)
        {
            BlockPos pos = start.Relative(direction, i + 1);
            if (!level.HasChunkAt(pos))
                return i;
            float depth = GetDepth(level, pos, direction, boxes);
            if (depth == Gap)
                continue;
            return depth == 0.0f ? i : Math.Min(i + depth + Overlap, longest);
        }

        return longest;
    }

    private static float GetDepth(Level level, BlockPos pos, Direction direction, List<AABB> boxes)
    {
        BlockState state = level.GetBlockState(pos);
        Block block = state.GetBlock();
        if (s_transparent.Contains(block))
            return Gap;
        boxes.Clear();
        block.AddCollisionAABBs(state, level, pos,
            AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0), boxes, null, false);
        if (boxes.Count == 0)
            return Gap;
        float deepest = 0.0f;
        foreach ((double across, double up) in s_rays)
        {
            float depth = GetDepth(boxes, pos, direction, across, up);
            if (depth == Gap)
                return Gap;
            deepest = Math.Max(deepest, depth);
        }

        return deepest;
    }

    private static float GetDepth(List<AABB> boxes, BlockPos pos, Direction direction, double across, double up)
    {
        double nearest = double.MaxValue;
        foreach (AABB box in boxes)
        {
            double near;
            bool hit;
            if (direction.Axis == DirectionAxis.X)
            {
                near = direction.StepX > 0 ? box.MinX - pos.X : pos.X + 1 - box.MaxX;
                hit = Covers(box.MinY, box.MaxY, pos.Y + up) && Covers(box.MinZ, box.MaxZ, pos.Z + across);
            }
            else if (direction.Axis == DirectionAxis.Y)
            {
                near = direction.StepY > 0 ? box.MinY - pos.Y : pos.Y + 1 - box.MaxY;
                hit = Covers(box.MinX, box.MaxX, pos.X + across) && Covers(box.MinZ, box.MaxZ, pos.Z + up);
            }
            else
            {
                near = direction.StepZ > 0 ? box.MinZ - pos.Z : pos.Z + 1 - box.MaxZ;
                hit = Covers(box.MinX, box.MaxX, pos.X + across) && Covers(box.MinY, box.MaxY, pos.Y + up);
            }

            if (hit)
                nearest = Math.Min(nearest, near);
        }

        return nearest == double.MaxValue ? Gap : Math.Max((float)nearest, 0.0f);
    }

    private static bool Covers(double min, double max, double point) => point >= min && point <= max;
}
