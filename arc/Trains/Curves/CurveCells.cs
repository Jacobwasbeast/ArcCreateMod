using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcCreate.Trains.Curves;

internal sealed class CurveCells
{
    private const double Drop = 0.25;

    private readonly Dictionary<(int X, int Z), double> _heights = new();
    private readonly Vector3d _centre;

    private (int X, int Z)? _last;
    private (int X, int Z)? _second;
    private (int X, int Z)? _third;

    private CurveCells(Curve curve)
    {
        CurveShape shape = curve.Shape;
        _centre = (curve.First.Start + curve.Second.Start) * 0.5;
        for (int i = 0; i < shape.Segments; i++)
        {
            CurvePoint point = shape.GetPoint(shape.GetSegmentCentre(i));
            Add(point.Position + new Vector3d(0.0, CurveShape.RailLift, 0.0) - point.Up * Drop);
        }
    }

    internal static List<BlockPos> Find(Curve curve)
    {
        var cells = new List<BlockPos>();
        foreach (((int x, int z), double y) in new CurveCells(curve)._heights)
            cells.Add(new BlockPos(x, Mth.Floor(y) + 1, z));
        return cells;
    }

    private void Add(Vector3d point)
    {
        (int X, int Z) cell = (Mth.Floor(point.X), Mth.Floor(point.Z));
        bool isKnown = _heights.TryGetValue(cell, out double height);
        if (isKnown && height <= point.Y)
            return;
        _heights[cell] = point.Y;
        if (!isKnown)
            Trim(cell);
    }

    private void Trim((int X, int Z) cell)
    {
        if (_last is { } last && _second is { } second && _third is { } third)
        {
            bool cutsAtLast = IsCorner(second, last, cell);
            bool cutsAtSecond = IsCorner(third, second, last);
            bool isLastOuter = GetDistance(last) > GetDistance(second);
            if (cutsAtSecond)
            {
                bool dropsLast = cutsAtLast && isLastOuter;
                _heights.Remove(dropsLast ? last : second);
                if (!dropsLast)
                    _second = last;
                _last = cell;
                return;
            }
        }

        _third = _second;
        _second = _last;
        _last = cell;
    }

    private double GetDistance((int X, int Z) cell)
    {
        double x = cell.X + 0.5 - _centre.X;
        double z = cell.Z + 0.5 - _centre.Z;
        return x * x + z * z;
    }

    private static bool IsCorner((int X, int Z) from, (int X, int Z) via, (int X, int Z) to)
    {
        int firstX = via.X - from.X;
        int firstZ = via.Z - from.Z;
        int secondX = to.X - via.X;
        int secondZ = to.Z - via.Z;
        return Math.Abs(firstX) + Math.Abs(firstZ) == 1 && Math.Abs(secondX) + Math.Abs(secondZ) == 1 &&
               firstX != secondX && firstZ != secondZ;
    }
}
