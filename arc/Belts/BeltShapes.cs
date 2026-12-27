using System;
using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Belts;

internal static class BeltShapes
{
    private const int Pixels = 16;
    private const int Half = Pixels / 2;
    private const int Side = 1;
    private const int Bottom = 3;
    private const int Top = 13;
    private const int SlopeHeight = 11;
    private const int SlopeLow = -5;
    private const int SlopeHigh = 10;
    private const int WalkTop = 19;

    private static readonly AABB[] s_flat = MakeOutlines(BeltSlope.Horizontal);
    private static readonly AABB[] s_sloped = MakeOutlines(BeltSlope.Upward);
    private static readonly AABB[] s_vertical = MakeOutlines(BeltSlope.Vertical);
    private static readonly AABB[] s_sideways = MakeOutlines(BeltSlope.Sideways);
    private static readonly Dictionary<(BeltSlope, BeltPart, Direction, bool), AABB[]> s_slopes = MakeSlopes();

    internal static AABB GetOutline(BeltSlope slope, Direction facing)
    {
        AABB[] outlines = slope.IsDiagonal ? s_sloped
            : slope == BeltSlope.Vertical ? s_vertical
            : slope == BeltSlope.Sideways ? s_sideways
            : s_flat;
        return outlines[facing.Axis == DirectionAxis.X ? 0 : 1];
    }

    internal static AABB[] GetSlope(BeltSlope slope, BeltPart part, Direction facing, bool riding)
    {
        return s_slopes[(slope, part == BeltPart.Pulley ? BeltPart.Middle : part, facing, riding)];
    }

    private static AABB[] MakeOutlines(BeltSlope slope)
    {
        return new[] { MakeOutline(slope, Direction.East), MakeOutline(slope, Direction.South) };
    }

    private static AABB MakeOutline(BeltSlope slope, Direction facing)
    {
        if (slope == BeltSlope.Vertical)
            return MakeBox(facing, Bottom, Top, 0, Pixels, Side);
        if (slope == BeltSlope.Sideways)
            return MakeBox(facing, 0, Pixels, Side, Pixels - Side, Bottom);
        return slope.IsDiagonal
            ? MakeBox(facing, 0, Pixels, 0, Pixels, Side)
            : MakeBox(facing, 0, Pixels, Bottom, Top, Side);
    }

    private static Dictionary<(BeltSlope, BeltPart, Direction, bool), AABB[]> MakeSlopes()
    {
        var slopes = new Dictionary<(BeltSlope, BeltPart, Direction, bool), AABB[]>();
        foreach (BeltSlope slope in new[] { BeltSlope.Upward, BeltSlope.Downward })
            foreach (BeltPart part in new[] { BeltPart.Start, BeltPart.Middle, BeltPart.End })
                foreach (Direction facing in new[] { Direction.North, Direction.East, Direction.South, Direction.West })
                {
                    slopes[(slope, part, facing, true)] = MakeSlope(slope, part, facing, int.MinValue, int.MaxValue);
                    slopes[(slope, part, facing, false)] = MakeSlope(slope, part, facing, 0, WalkTop);
                }

        return slopes;
    }

    private static AABB[] MakeSlope(BeltSlope slope, BeltPart part, Direction facing, int floor, int ceiling)
    {
        var boxes = new List<AABB>();
        int from = 0;
        int to = Pixels;
        if (part == BeltPart.Start)
        {
            boxes.Add(MakeBox(facing, 0, Half, Bottom, Top, Side));
            from = Half;
        }
        else if (part == BeltPart.End)
        {
            boxes.Add(MakeBox(facing, Half, Pixels, Bottom, Top, Side));
            to = Half;
        }

        for (int i = from; i < to; i++)
        {
            int bottom = slope == BeltSlope.Upward ? SlopeLow + i : SlopeHigh - i;
            int top = Math.Min(bottom + SlopeHeight, ceiling);
            boxes.Add(MakeBox(facing, i, i + 1, Math.Max(bottom, floor), top, Side));
        }

        return boxes.ToArray();
    }

    private static AABB MakeBox(Direction facing, int from, int to, int bottom, int top, int inset)
    {
        bool backwards = facing.StepX + facing.StepZ < 0;
        double near = (backwards ? Pixels - to : from) / (double)Pixels;
        double far = (backwards ? Pixels - from : to) / (double)Pixels;
        double left = inset / (double)Pixels;
        double low = bottom / (double)Pixels;
        double high = top / (double)Pixels;
        return facing.Axis == DirectionAxis.X
            ? AABB.NewPermanent(near, low, left, far, high, 1.0 - left)
            : AABB.NewPermanent(left, low, near, 1.0 - left, high, far);
    }
}
