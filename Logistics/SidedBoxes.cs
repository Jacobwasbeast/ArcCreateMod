using System;
using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Logistics;

internal sealed class SidedBoxes
{
    private const int Sides = 4;
    private const double Pixels = 16.0;

    private readonly AABB[][] _boxes = new AABB[Sides][];
    private readonly AABB[] _outlines = new AABB[Sides];

    internal SidedBoxes(params (double X0, double Y0, double Z0, double X1, double Y1, double Z1)[] north)
    {
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            AABB[] turned = Array.ConvertAll(north, box => Turn(box, side));
            _boxes[side.Data2D] = turned;
            _outlines[side.Data2D] = Surround(turned);
        }
    }

    internal static AABB Make((double X0, double Y0, double Z0, double X1, double Y1, double Z1) box)
    {
        return AABB.NewPermanent(box.X0 / Pixels, box.Y0 / Pixels, box.Z0 / Pixels, box.X1 / Pixels, box.Y1 / Pixels,
            box.Z1 / Pixels);
    }

    internal static AABB Surround(IEnumerable<AABB> boxes)
    {
        AABB all = null;
        foreach (AABB box in boxes)
            all = all == null
                ? box
                : AABB.NewPermanent(Math.Min(all.MinX, box.MinX), Math.Min(all.MinY, box.MinY),
                    Math.Min(all.MinZ, box.MinZ), Math.Max(all.MaxX, box.MaxX), Math.Max(all.MaxY, box.MaxY),
                    Math.Max(all.MaxZ, box.MaxZ));
        return all;
    }

    internal AABB[] Get(Direction side) => _boxes[side.Data2D];

    internal AABB GetOutline(Direction side) => _outlines[side.Data2D];

    private static AABB Turn((double X0, double Y0, double Z0, double X1, double Y1, double Z1) box, Direction side)
    {
        if (side == Direction.North)
            return Make(box);
        if (side == Direction.South)
            return Make((Pixels - box.X1, box.Y0, Pixels - box.Z1, Pixels - box.X0, box.Y1, Pixels - box.Z0));
        return side == Direction.East
            ? Make((Pixels - box.Z1, box.Y0, box.X0, Pixels - box.Z0, box.Y1, box.X1))
            : Make((box.Z0, box.Y0, Pixels - box.X1, box.Z1, box.Y1, Pixels - box.X0));
    }
}
