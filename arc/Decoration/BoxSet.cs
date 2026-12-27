using System;
using System.Collections.Generic;
using ArcCreate.Logistics;
using ConsolesForever.Blocks;
using ConsolesForever.Core;

namespace ArcCreate.Decoration;

public sealed class BoxSet
{
    private readonly AABB[] _boxes;

    internal BoxSet(params (double X0, double Y0, double Z0, double X1, double Y1, double Z1)[] boxes) : this(
        Array.ConvertAll(boxes, SidedBoxes.Make))
    {
    }

    internal BoxSet(AABB[] boxes)
    {
        _boxes = boxes;
        Outline = SidedBoxes.Surround(boxes);
    }

    internal AABB Outline { get; }

    internal void AddCollisions(Block block, BlockPos pos, AABB entityBox, List<AABB> collidingBoxes)
    {
        foreach (AABB box in _boxes)
            block.AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    internal void AddOutlines(BlockPos pos, List<AABB> boxes)
    {
        foreach (AABB box in _boxes)
            boxes.Add(box.Move(pos));
    }

    internal HitResult Clip(Block block, BlockPos pos, Vec3 from, Vec3 to)
    {
        HitResult nearest = null;
        double best = double.MaxValue;
        foreach (AABB box in _boxes)
        {
            HitResult hit = block.Clip(pos, from, to, box);
            if (hit == null)
                continue;
            double distance = hit.Location.DistanceToSqr(from);
            if (distance >= best)
                continue;
            best = distance;
            nearest = hit;
        }

        return nearest;
    }
}
