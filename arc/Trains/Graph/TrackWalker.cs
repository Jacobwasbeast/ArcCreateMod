using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Graph;

internal static class TrackWalker
{
    private const double HalfPiece = 0.5;

    internal static List<TrackExit> Walk(Level anyLevel, TrackNodeLocation from, bool isLinear)
    {
        Level level = Railway.FindLevel(anyLevel, from.Dimension);
        var exits = new List<TrackExit>();
        foreach (BlockPos pos in from.FindAdjacent())
        {
            Railway.Load(level, pos);
            BlockState state = level.GetBlockState(pos);
            if (TrackBlock.Is(state))
                AddExits(level, pos, state, isLinear, from, exits);
        }

        return exits;
    }

    internal static List<TrackExit> FindExits(Level level, BlockPos pos, BlockState state, bool isLinear)
    {
        var exits = new List<TrackExit>();
        AddExits(level, pos, state, isLinear, null, exits);
        return exits;
    }

    internal static Vector3d GetCentre(BlockPos pos, TrackShape shape)
    {
        return new Vector3d(pos.X + 0.5, pos.Y + shape.CentreHeight, pos.Z + 0.5);
    }

    private static void AddExits(Level level, BlockPos pos, BlockState state, bool isLinear, TrackNodeLocation? from,
        List<TrackExit> exits)
    {
        TrackShape shape = TrackBlock.ShapeOf(state);
        Vector3d centre = GetCentre(pos, shape);
        int dimension = Railway.GetDimension(level);
        var joint = level.GetBlockEntity(pos) as JointTrackBlockEntity;
        foreach (Vector3d axis in shape.Axes)
        {
            Vector3d ahead = centre + axis * HalfPiece;
            Vector3d behind = centre - axis * HalfPiece;
            if (shape.IsJunction)
            {
                AddPiece(centre, behind);
                AddPiece(centre, ahead);
            }
            else
                AddPiece(ahead, behind);

            void AddPiece(Vector3d first, Vector3d second)
            {
                AddReachable(from, exits, MakeStraight(first, axis), MakeStraight(second, axis));
            }

            TrackExit MakeStraight(Vector3d end, Vector3d along)
            {
                int lift = shape.IsJunction ? 0 : joint?.Tilt.GetLift(end) ?? 0;
                return new TrackExit(TrackNodeLocation.At(end, dimension, lift), shape.Normal, along, null, false);
            }
        }

        if (isLinear || joint == null)
            return;
        foreach (Curve curve in joint.Curves)
            AddReachable(from, exits, MakeCurved(curve.First, curve.Reverse(), dimension),
                MakeCurved(curve.Second, curve, dimension));
        if (joint.Bound is { } far)
            AddFar(level, far, shape, centre, from, exits);
    }

    private static void AddFar(Level nearLevel, FarTrack far, TrackShape shape, Vector3d centre,
        TrackNodeLocation? from, List<TrackExit> exits)
    {
        if (Railway.FindLevel(nearLevel, far.Dimension) is not { } level)
            return;
        Railway.Load(level, far.Pos);
        BlockState state = level.GetBlockState(far.Pos);
        if (!TrackBlock.Is(state) || !TrackBlock.ShapeOf(state).IsPortal)
            return;
        TrackShape farShape = TrackBlock.ShapeOf(state);
        Vector3d axis = shape.Axes[0];
        Vector3d end = centre + axis * HalfPiece;
        Vector3d farEnd = GetCentre(far.Pos, farShape) + farShape.Axes[0] * HalfPiece;
        AddReachable(from, exits,
            new TrackExit(TrackNodeLocation.At(end, Railway.GetDimension(nearLevel)), shape.Normal, axis, null, true),
            new TrackExit(TrackNodeLocation.At(farEnd, far.Dimension), farShape.Normal, axis, null, true));
    }

    private static TrackExit MakeCurved(CurveEnd end, Curve leading, int dimension)
    {
        return new TrackExit(TrackNodeLocation.At(end.Start, dimension, end.Lift), end.Normal, null, leading, true);
    }

    private static void AddReachable(TrackNodeLocation? from, List<TrackExit> exits, TrackExit first, TrackExit second)
    {
        bool isFirst = first.Location == from;
        bool isSecond = second.Location == from;
        if (from != null && !isFirst && !isSecond)
            return;
        if (!isFirst)
            exits.Add(first);
        if (!isSecond)
            exits.Add(second);
    }
}
