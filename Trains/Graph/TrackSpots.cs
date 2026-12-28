using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Targets;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Graph;

internal static class TrackSpots
{
    private const double Tolerance = 1.0 / 4096.0;
    private const int MostSteps = 100;
    private const double FarthestNode = 32.0;
    private const double SegmentLength = 0.5;

    internal static TrackSpot? Find(Level level, TrackPick pick)
    {
        BlockState state = level.GetBlockState(pick.Pos);
        if (!TrackBlock.Is(state))
            return null;
        return pick.CurveTarget is { } target
            ? FindOnCurve(level, pick, state, target)
            : FindOnPiece(level, pick.Pos, state,
                TrackBlock.ShapeOf(state).Axes[0] * (pick.IsForward ? 1.0 : -1.0));
    }

    internal static TrackSpot? FindOnPiece(Level level, BlockPos pos, BlockState state, Vector3d axis)
    {
        Vector3d centre = TrackWalker.GetCentre(pos, TrackBlock.ShapeOf(state));
        TrackNodeLocation middle = TrackNodeLocation.At(centre, Railway.GetDimension(level));
        if (Railway.Of(level).FindGraph(middle) is { } graph)
            foreach (TrackEdge edge in graph.FindNode(middle).Edges)
                if (IsAlong(edge.LeavingDirection, axis * -1.0))
                    return new TrackSpot(graph, edge.Ends, 0.0);
        return FindBetween(level, pos, state, centre, axis);
    }

    private static TrackSpot? FindBetween(Level level, BlockPos pos, BlockState state, Vector3d centre, Vector3d axis)
    {
        (TrackGraph Graph, TrackNode Node, double Distance)? front = null;
        (TrackGraph Graph, TrackNode Node, double Distance)? back = null;
        foreach (TrackExit exit in TrackWalker.FindExits(level, pos, state, true))
        {
            Vector3d offset = Flatten(exit.Location.Position - centre);
            if (IsAlong(offset, Flatten(axis) * -1.0))
                front ??= FindNode(level, exit, axis * -1.0);
            else if (IsAlong(offset, Flatten(axis)))
                back ??= FindNode(level, exit, axis);
        }

        if (front is not { } ahead || back is not { } behind || ahead.Graph != behind.Graph)
            return null;
        return new TrackSpot(ahead.Graph, new EdgeEnds(behind.Node.Location, ahead.Node.Location),
            behind.Distance + axis.Length / 2.0);
    }

    private static (TrackGraph Graph, TrackNode Node, double Distance)? FindNode(Level level, TrackExit exit,
        Vector3d along)
    {
        double distance = 0.0;
        for (int step = 0; step < MostSteps && distance < FarthestNode; step++)
        {
            if (Railway.Of(level).FindGraph(exit.Location) is { } graph)
                return (graph, graph.FindNode(exit.Location), distance);
            TrackExit next = TrackWalker.Walk(level, exit.Location, true)
                .Find(other => IsAlong(other.Location.Position - exit.Location.Position, along));
            if (next == null)
                return null;
            distance += (next.Location.Position - exit.Location.Position).Length;
            exit = next;
        }

        return null;
    }

    private static TrackSpot? FindOnCurve(Level level, TrackPick pick, BlockState state, BlockPos target)
    {
        if (JointTrackBlockEntity.At(level, pick.Pos)?.FindCurve(target) is not { IsPrimary: true } curve)
            return null;
        TrackNodeLocation far =
            TrackNodeLocation.At(curve.Second.Start, Railway.GetDimension(level), curve.Second.Lift);
        foreach (TrackExit exit in TrackWalker.FindExits(level, pick.Pos, state, true))
        {
            var ends = new EdgeEnds(exit.Location, far);
            if (Railway.Of(level).FindGraph(far) is not { } graph || graph.FindEdge(ends) is not { } edge)
                continue;
            double position = (pick.Segment + 1) * SegmentLength;
            return pick.IsForward
                ? new TrackSpot(graph, ends.Reverse(), edge.Length - position)
                : new TrackSpot(graph, ends, position);
        }

        return null;
    }

    private static bool IsAlong(Vector3d first, Vector3d second)
    {
        return (first.Normalize() - second.Normalize()).LengthSquared < Tolerance;
    }

    private static Vector3d Flatten(Vector3d vector) => new(vector.X, 0.0, vector.Z);
}
