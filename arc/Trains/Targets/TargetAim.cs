using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Aiming;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Targets;

internal static class TargetAim
{
    private const double Spacing = 0.75;
    private const double SamePlace = 0.25;

    internal static TrackPick Find(Level level, BlockPos pos, Vector3d look)
    {
        Vector3d best = default;
        double nearest = double.MinValue;
        foreach (Vector3d axis in TrackBlock.ShapeOf(level.GetBlockState(pos)).Axes)
        {
            double match = Math.Abs(axis.Normalize().Dot(look));
            if (match <= nearest)
                continue;
            nearest = match;
            best = axis;
        }

        return new TrackPick(pos, best.X * look.X + best.Z * look.Z < 0.0);
    }

    internal static TrackPick Find(CurveHit hit, Vector3d look)
    {
        CurveShape shape = hit.Curve.Shape;
        Vector3d along = shape.GetPoint(shape.GetSegmentStart(hit.Segment + 1)).Along;
        return new TrackPick(hit.Joint.Pos, along.Dot(look) < 0.0, hit.Curve.Target, hit.Segment);
    }

    internal static string FindProblem(Level level, TrackPick pick, EdgePointKind kind)
    {
        BlockState state = level.GetBlockState(pick.Pos);
        if (!TrackBlock.Is(state))
            return "invalid";
        if (pick.CurveTarget == null && TrackBlock.ShapeOf(state).IsJunction)
            return "no_junctions";
        if (TrackSpots.Find(level, pick) is not { Edge: { } edge } spot)
            return "invalid";
        foreach (EdgePoint point in edge.Data.Points)
        {
            double distance = Math.Abs(spot.Position - point.GetPositionOn(edge));
            if (distance <= Spacing && (distance >= SamePlace || !point.CanShareWith(kind, pick.IsForward)))
                return "occupied";
        }

        return null;
    }
}
