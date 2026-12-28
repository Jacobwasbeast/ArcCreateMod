using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Decoration.Metalwork;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Trains.Placement;

internal sealed class TrackPaver
{
    private const double DiagonalFill = 0.45;
    private const double CurveDepth = 1.125;
    private const double RailReach = 0.97;
    private const double HalfBlock = 0.5;

    private static readonly Vector3d s_up = new(0.0, 1.0, 0.0);

    private readonly Level _level;
    private readonly Block _block;
    private readonly SlabBlock _slab;
    private readonly BlockState _whole;
    private readonly bool _places;
    private readonly HashSet<BlockPos> _visited = new();

    private int _used;

    private TrackPaver(Level level, Block block, bool places)
    {
        _level = level;
        _block = block;
        _slab = (block as SlabBlock)?.GetHalf();
        _whole = (_slab == null ? block : _slab.GetDouble()).DefaultBlockState;
        _places = places;
    }

    private bool PavesSidesOnly => _block is WallBlock or GirderBlock;

    internal static bool IsPavement(Level level, BlockPos pos, ItemInstance stack)
    {
        return stack.GetItem() is BlockItem { Block: { } block } && block is not IEntityBlock &&
               !CreateTracks.UnfitForPaving.Contains(stack.GetItem()) &&
               block.DefaultBlockState.GetClipAABB(level, pos) != null &&
               block.DefaultBlockState.GetMaterial().IsSolid();
    }

    internal static int Pave(Level level, TrackPlan plan, Block block, bool places)
    {
        var paver = new TrackPaver(level, block, places);
        paver.PaveRun(plan.First, plan.Curve != null);
        paver.PaveRun(plan.Second, plan.Curve != null);
        if (plan.Curve != null)
            paver.PaveCurve(plan.Curve);
        return paver._used;
    }

    private void PaveRun(TrackRun run, bool joinsCurve)
    {
        int length = joinsCurve ? run.Extent + 1 : run.Extent;
        Vector3d start = Vector3d.CentreOf(run.Pos.Below());
        Vector3d across = run.Axis.Cross(s_up);
        Vector3d alongFill = run.Along * DiagonalFill;
        Vector3d acrossFill = across.Normalize() * DiagonalFill;
        BlockState state = GetRunState(run.Axis);
        for (int step = 0; step < length; step++)
        {
            Vector3d centre = start + run.Axis * step;
            Place(centre + across, state);
            Place(centre - across, state);
            if (PavesSidesOnly)
                continue;
            Place(centre, state);
            if (step < length - 1)
                PlaceBeside(centre + alongFill, acrossFill, state);
            if (step > 0)
                PlaceBeside(centre - alongFill, acrossFill, state);
        }
    }

    private void PlaceBeside(Vector3d centre, Vector3d across, BlockState state)
    {
        Place(centre + across, state);
        Place(centre - across, state);
    }

    private BlockState GetRunState(Vector3d axis)
    {
        return _block is GirderBlock girder && axis.LengthSquared == 1.0
            ? girder.GetBeam(axis.GetNearest().Axis)
            : _whole;
    }

    private void PaveCurve(Curve curve)
    {
        if (PavesSidesOnly)
        {
            _used += CurveItems.CountGirders(curve);
            return;
        }

        foreach (((int x, int z), double height) in FindHeights(curve.Shape))
        {
            var pos = new BlockPos(x, Mth.Floor(height), z);
            if (_slab == null || height - pos.Y < HalfBlock)
            {
                Place(pos, _whole, _slab == null ? 1 : 2);
                continue;
            }

            BlockState half = _slab.DefaultBlockState;
            Place(pos.Above(), half.SetValue(HalfSlabBlock.Type, HalfSlabBlock.Bottom), 1);
            Place(pos, half.SetValue(HalfSlabBlock.Type, HalfSlabBlock.Top), 1);
        }
    }

    private static Dictionary<(int X, int Z), double> FindHeights(CurveShape shape)
    {
        var heights = new Dictionary<(int X, int Z), double>();
        for (int segment = 0; segment < shape.Segments; segment++)
        {
            CurvePoint point = shape.GetPoint(shape.GetSegmentStart(segment) + HalfBlock / shape.Segments);
            Vector3d below = point.Position + new Vector3d(0.0, CurveShape.RailLift, 0.0) - point.Up * CurveDepth;
            for (int side = -1; side <= 1; side++)
            {
                Vector3d at = below + point.Across * (RailReach * side);
                (int, int) cell = (Mth.Floor(at.X), Mth.Floor(at.Z));
                if (!heights.TryGetValue(cell, out double height) || height > at.Y)
                    heights[cell] = at.Y;
            }
        }

        return heights;
    }

    private void Place(Vector3d at, BlockState state) => Place(at.ToBlockPos(), state, _slab == null ? 1 : 2);

    private void Place(BlockPos pos, BlockState state, int cost)
    {
        if (!_visited.Add(pos) || !_level.GetBlockState(pos).GetMaterial().IsReplaceable())
            return;
        _used += cost;
        if (_places)
            _level.SetBlock(pos, state, Block.UpdateAll, false);
    }
}
