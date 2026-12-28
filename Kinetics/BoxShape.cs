using System;
using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Kinetics;

internal sealed class BoxShape
{
    private const double Centre = 8.0;
    private const double Pixels = 16.0;
    private const int AxisCount = 3;

    private readonly AABB[][] _boxes = new AABB[Direction.Values.Count * AxisCount][];
    private readonly AABB[] _outlines = new AABB[Direction.Values.Count * AxisCount];

    internal BoxShape(params (double X, double Y, double Z, double ToX, double ToY, double ToZ)[] boxes)
    {
        foreach (Direction up in Direction.Values)
        foreach (DirectionAxis along in DirectionAxis.Values)
        {
            if (along == up.Axis)
                continue;
            int index = GetIndex(up, along);
            _boxes[index] = Array.ConvertAll(boxes, box => Orient(box, up, along));
            _outlines[index] = Surround(_boxes[index]);
        }
    }

    internal AABB GetOutline(Direction up, DirectionAxis along) => _outlines[GetIndex(up, along)];

    internal void Collide(BlockPos pos, AABB entityBox, List<AABB> found, Direction up, DirectionAxis along)
    {
        foreach (AABB box in _boxes[GetIndex(up, along)])
        {
            AABB placed = box.Move(pos);
            if (entityBox.Intersects(placed))
                found.Add(placed);
        }
    }

    private static int GetIndex(Direction up, DirectionAxis along) => up.Data3D * AxisCount + (int)along.Id;

    private static AABB Orient((double X, double Y, double Z, double ToX, double ToY, double ToZ) box, Direction up,
        DirectionAxis along)
    {
        double[] low = new double[AxisCount];
        double[] high = new double[AxisCount];
        foreach (DirectionAxis axis in DirectionAxis.Values)
        {
            int id = (int)axis.Id;
            bool isUp = axis == up.Axis;
            low[id] = isUp ? box.Y : axis == along ? box.Z : box.X;
            high[id] = isUp ? box.ToY : axis == along ? box.ToZ : box.ToX;
            if (isUp && !AxisMath.IsPositive(up))
                (low[id], high[id]) = (2.0 * Centre - high[id], 2.0 * Centre - low[id]);
        }

        return AABB.NewPermanent(low[0] / Pixels, low[1] / Pixels, low[2] / Pixels, high[0] / Pixels,
            high[1] / Pixels, high[2] / Pixels);
    }

    private static AABB Surround(AABB[] boxes)
    {
        AABB all = boxes[0];
        foreach (AABB box in boxes)
            all = AABB.NewPermanent(Math.Min(all.MinX, box.MinX), Math.Min(all.MinY, box.MinY),
                Math.Min(all.MinZ, box.MinZ), Math.Max(all.MaxX, box.MaxX), Math.Max(all.MaxY, box.MaxY),
                Math.Max(all.MaxZ, box.MaxZ));
        return all;
    }
}
