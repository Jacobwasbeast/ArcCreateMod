using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Plants;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Worldshaping.Brushes;

internal sealed class SearchBrush : Brush
{
    private const int Largest = 10;
    private const int GridSize = Largest * 2 + 1;

    private static readonly ShaperTool[] s_surfaceTools = { ShaperTool.Overlay, ShaperTool.Replace, ShaperTool.Clear };
    private static readonly ShaperTool[] s_clusterTools = { ShaperTool.Replace, ShaperTool.Clear };

    [ThreadStatic] private static bool[] t_visited;
    [ThreadStatic] private static Queue<BlockPos> t_frontier;

    private readonly bool _isSurface;

    internal SearchBrush(string id, bool isSurface) : base(id, "range")
    {
        _isSurface = isSurface;
    }

    internal override ShaperTool[] Tools => _isSurface ? s_surfaceTools : s_clusterTools;
    internal override bool DependsOnWorld => true;

    internal override int GetSmallest(int index) => 1;

    internal override int GetLargest(int index) => Largest;

    internal override ShaperTool Redirect(ShaperTool tool) => tool == ShaperTool.Overlay ? ShaperTool.Place : tool;

    internal override void AddPositions(Level level, BlockPos target, Direction face, BlockPos size, ShaperTool tool,
        List<BlockPos> positions)
    {
        Block wanted = level.GetBlockState(target).GetBlock();
        bool isPlacing = tool == ShaperTool.Overlay;
        bool ignoresKind = size.Z == 0;
        BlockPos start = isPlacing ? target.Relative(face) : target;
        Queue<BlockPos> frontier = t_frontier ??= new Queue<BlockPos>();
        t_visited ??= new bool[GridSize * GridSize * GridSize];
        Array.Clear(t_visited);
        frontier.Clear();
        Visit(frontier, start, start);
        while (frontier.TryDequeue(out BlockPos pos))
        {
            if (start.DistSqr(pos) >= size.X * size.X ||
                !(isPlacing
                    ? MayPlace(level, pos, face, wanted, ignoresKind)
                    : MayReplace(level, pos, face, wanted, ignoresKind)))
                continue;
            positions.Add(pos);
            AddNeighbours(frontier, start, pos, face, size.Y == 0);
        }
    }

    private void AddNeighbours(Queue<BlockPos> frontier, BlockPos start, BlockPos pos, Direction face,
        bool searchesDiagonals)
    {
        for (int x = -1; x <= 1; x++)
            for (int y = -1; y <= 1; y++)
                for (int z = -1; z <= 1; z++)
                    if ((searchesDiagonals || Math.Abs(x) + Math.Abs(y) + Math.Abs(z) < 2) &&
                        (!_isSurface || AxisMath.Along(face.Axis, new BlockPos(x, y, z)) == 0))
                        Visit(frontier, start, pos.Offset(x, y, z));
    }

    private static void Visit(Queue<BlockPos> frontier, BlockPos start, BlockPos pos)
    {
        int cell = ((pos.X - start.X + Largest) * GridSize + pos.Y - start.Y + Largest) * GridSize + pos.Z - start.Z +
                   Largest;
        if (t_visited[cell])
            return;
        t_visited[cell] = true;
        frontier.Enqueue(pos);
    }

    private bool MayReplace(Level level, BlockPos pos, Direction face, Block wanted, bool ignoresKind)
    {
        BlockState state = level.GetBlockState(pos);
        return !state.GetBlock().IsIndestructible() && (ignoresKind || state.GetBlock() == wanted) &&
               !state.GetMaterial().IsReplaceable() && !(_isSurface && IsCovered(level, pos.Relative(face), face));
    }

    private static bool IsCovered(Level level, BlockPos pos, Direction face)
    {
        BlockState state = level.GetBlockState(pos);
        return state.GetBlock() is not LeafBlock &&
               state.GetBlockFaceShape(level, pos, face.GetOpposite()) == BlockFaceShape.Solid;
    }

    private static bool MayPlace(Level level, BlockPos pos, Direction face, Block wanted, bool ignoresKind)
    {
        BlockState below = level.GetBlockState(pos.Relative(face.GetOpposite()));
        return !below.GetMaterial().IsReplaceable() && (ignoresKind || below.GetBlock() == wanted) &&
               level.GetBlockState(pos).GetMaterial().IsReplaceable();
    }
}
