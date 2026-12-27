using System;
using System.Collections.Generic;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Stock.Gauges;

internal readonly struct GaugePath
{
    private const int LastResort = 4;
    private const int LongestLeg = 100;
    private const double Probe = 1.0 / 128.0;

    private static readonly Direction[] s_acrossFirst =
    {
        Direction.West, Direction.East, Direction.South, Direction.North
    };

    private static readonly Direction[] s_alongFirst =
    {
        Direction.South, Direction.North, Direction.West, Direction.East
    };

    private readonly Level _level;
    private readonly GaugeFrame _frame;
    private readonly GaugePlace _to;
    private readonly int _across;
    private readonly int _along;

    internal GaugePath(Level level, GaugeFrame frame, GaugePlace from, GaugePlace to)
    {
        _level = level;
        _frame = frame;
        _to = to;
        (_across, _along) = Measure(frame, from, to);
    }

    internal static (int Across, int Along) Measure(GaugeFrame frame, GaugePlace from, GaugePlace to)
    {
        BlockPos offset = to.Pos - from.Pos;
        return (2 * GaugeFrame.Measure(offset, frame.Across) + GaugeSlots.OffsetX(to.Slot) -
                GaugeSlots.OffsetX(from.Slot),
            2 * GaugeFrame.Measure(offset, frame.Along) + GaugeSlots.OffsetZ(to.Slot) -
            GaugeSlots.OffsetZ(from.Slot));
    }

    internal List<Direction> Find(int? bend)
    {
        if (bend is { } chosen)
            return Make(chosen);
        for (int option = 0; option < LastResort; option++)
        {
            List<Direction> path = Make(option);
            if (IsClear(path))
                return path;
        }

        return Make(LastResort);
    }

    private List<Direction> Make(int option)
    {
        var path = new List<Direction>(Math.Abs(_across) + Math.Abs(_along));
        (int across, int along) = (0, 0);
        if (option > 1)
        {
            bool isAcrossFlipped = _across > 0 ^ option % 2 == 1;
            bool isAlongFlipped = _along > 0 ^ option % 2 == 0;
            across = Halve(_across, !isAcrossFlipped);
            along = Halve(_along, !isAlongFlipped);
        }

        Direction last = Travel(path, across, along, option, null);
        Travel(path, _across - across, _along - along, option, last);
        return path;
    }

    private static int Halve(int length, bool isRoundedUp) => length + (isRoundedUp ? 1 : 0) >> 1;

    private static Direction Travel(List<Direction> path, int across, int along, int option, Direction last)
    {
        bool startsAlong = option == LastResort ? Math.Abs(along) > Math.Abs(across) : option % 2 == 1;
        Direction[] order = startsAlong ? s_alongFirst : s_acrossFirst;
        Direction current = last;
        for (int i = 0; i < LongestLeg && (across != 0 || along != 0); i++)
        {
            foreach (Direction side in order)
                if (side != last?.GetOpposite() &&
                    (current == null || Left(across, along, side) < Left(across, along, current)))
                    current = side;
            last = current;
            across += current.StepX;
            along += current.StepZ;
            path.Add(current);
        }

        return last;
    }

    private static int Left(int across, int along, Direction side)
    {
        return Math.Abs(across + side.StepX) + Math.Abs(along + side.StepZ);
    }

    private bool IsClear(List<Direction> path)
    {
        (float X, float Y, float Z) start = GaugeSlots.FindMiddle(_frame, _to.Slot);
        float across = 0.0f;
        float along = 0.0f;
        for (int i = 0; i < path.Count - 1; i++)
        {
            across += path[i].StepX * GaugeSlots.Spacing;
            along += path[i].StepZ * GaugeSlots.Spacing;
            (float X, float Y, float Z) offset = _frame.Turn(across, 0.0f, along);
            if (IsBlocked(_to.Pos.X + start.X + offset.X, _to.Pos.Y + start.Y + offset.Y,
                    _to.Pos.Z + start.Z + offset.Z))
                return false;
        }

        return true;
    }

    private bool IsBlocked(double x, double y, double z)
    {
        var pos = new BlockPos(Mth.Floor(x), Mth.Floor(y), Mth.Floor(z));
        BlockState state = _level.GetBlockState(pos);
        var boxes = new List<AABB>();
        AABB probe = AABB.NewTemp(x - Probe, y - Probe, z - Probe, x + Probe, y + Probe, z + Probe);
        if (state.GetBlock() is not FactoryGaugeBlock)
        {
            state.GetBlock().AddCollisionAABBs(state, _level, pos, probe, boxes, null, false);
            return boxes.Count > 0;
        }

        state.GetBlock().GetOutlineAABBs(state, _level, pos, boxes);
        foreach (AABB box in boxes)
            if (box.Intersects(probe))
                return true;
        return false;
    }
}
