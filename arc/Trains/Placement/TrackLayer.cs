using Arc.Api.Tags;
using Arc.Api.Util;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Trains.Placement;

internal static class TrackLayer
{
    private static readonly Tag<Block> s_flowers = TagRegistry.Block(new Identifier("minecraft", "flowers"));

    internal static int Count(Level level, TrackPlan plan)
    {
        int needed = CountRun(level, plan.First, plan.Curve != null) + CountRun(level, plan.Second, plan.Curve != null);
        if (plan.Curve != null && JointTrackBlockEntity.At(level, plan.First.Last)?.FindCurve(plan.Second.Last) == null)
            needed += CurveItems.CountTracks(plan.Curve);
        return needed;
    }

    internal static void Lay(Level level, TrackPlan plan)
    {
        LayRun(level, plan.First, plan.Curve != null);
        LayRun(level, plan.Second, plan.Curve != null);
        if (plan.Curve == null || JointTrackBlockEntity.Make(level, plan.First.Last) is not { } first ||
            JointTrackBlockEntity.Make(level, plan.Second.Last) is not { } second)
            return;
        first.Add(plan.Curve);
        second.Add(plan.Curve.Reverse());
        first.Tilt.Apply();
        second.Tilt.Apply();
    }

    private static int CountRun(Level level, TrackRun run, bool joinsCurve)
    {
        int needed = 0;
        int length = GetLength(run, joinsCurve);
        for (int step = 0; step < length; step++)
            if (IsFree(level.GetBlockState(run.GetPos(step))))
                needed++;
        return needed;
    }

    private static void LayRun(Level level, TrackRun run, bool joinsCurve)
    {
        int length = GetLength(run, joinsCurve);
        for (int step = 0; step < length; step++)
        {
            BlockPos pos = run.GetPos(step);
            BlockState existing = level.GetBlockState(pos);
            if (TrackBlock.Is(existing))
                CrossOver(level, pos, existing, run.Shape);
            else if (IsFree(existing) || step == run.Extent)
                level.SetBlock(pos, CreateTracks.Track.DefaultBlockState.SetValue(TrackBlock.Shape, run.Shape),
                    Block.UpdateAll, false);
        }
    }

    private static void CrossOver(Level level, BlockPos pos, BlockState existing, TrackShape shape)
    {
        if (TrackShape.Cross(TrackBlock.ShapeOf(existing), shape) is { } crossing)
            TrackPropagator.Change(level, pos, () =>
                level.SetBlock(pos, existing.SetValue(TrackBlock.Shape, crossing), Block.UpdateAll, false));
    }

    private static int GetLength(TrackRun run, bool joinsCurve) => joinsCurve ? run.Extent + 1 : run.Extent;

    private static bool IsFree(BlockState state)
    {
        return state.GetMaterial().IsReplaceable() || s_flowers.Contains(state.GetBlock());
    }
}
