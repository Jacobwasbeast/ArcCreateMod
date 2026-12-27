using System.Collections.Generic;
using Arc.Api.Client.Rendering;
using ArcCreate.Kinetics;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Outlines;

internal sealed class ClusterOutline
{
    private const float Lift = 1.0f / 128.0f;

    private readonly HashSet<BlockPos> _cells;
    private readonly BlockPos _origin;
    private readonly List<(BlockPos From, BlockPos To)> _edges = new();
    private readonly List<(BlockPos Pos, Direction Side)> _faces = new();

    internal ClusterOutline(HashSet<BlockPos> cells, BlockPos origin)
    {
        _cells = cells;
        _origin = origin;
        foreach (BlockPos cell in cells)
            foreach (Direction side in Direction.Values)
                if (!cells.Contains(cell.Relative(side)))
                    _faces.Add((cell - origin, side));
        foreach (DirectionAxis axis in DirectionAxis.Values)
            FindEdges(axis);
    }

    internal static ClusterOutline Around(BlockPos from, BlockPos to)
    {
        BoundingBox area = BoundingBox.CreateProper(from.X, from.Y, from.Z, to.X, to.Y, to.Z);
        var cells = new HashSet<BlockPos>();
        for (int x = area.X0; x <= area.X1; x++)
            for (int y = area.Y0; y <= area.Y1; y++)
                for (int z = area.Z0; z <= area.Z1; z++)
                    if (x == area.X0 || x == area.X1 || y == area.Y0 || y == area.Y1 || z == area.Z0 || z == area.Z1)
                        cells.Add(new BlockPos(x, y, z));
        return new ClusterOutline(cells, from);
    }

    internal void Draw(WorldRenderContext context, int color, float width, StandaloneTexture face = null)
    {
        if (_cells.Count == 0)
            return;
        using var scope = new OutlineScope(context, _origin.X, _origin.Y, _origin.Z);
        BufferBuilder builder = Tesselator.GetInstance().Builder;
        if (face != null)
        {
            face.Bind();
            builder.Begin();
            builder.SetColor(color);
            foreach ((BlockPos pos, Direction side) in _faces)
                AddFace(builder, pos, side);
            builder.End();
        }

        GlStateManager.DisableTexture();
        builder.Begin();
        builder.SetColor(color);
        foreach ((BlockPos from, BlockPos to) in _edges)
            OutlineBars.Add(builder, from.X, from.Y, from.Z, to.X, to.Y, to.Z, width / 2.0f);
        builder.End();
        GlStateManager.EnableTexture();
    }

    private void FindEdges(DirectionAxis axis)
    {
        Direction along = AxisMath.Positive(axis);
        Direction first = AxisMath.Positive(AxisMath.Across(axis, true));
        Direction second = AxisMath.Positive(AxisMath.Across(axis, false));
        var visited = new HashSet<BlockPos>();
        foreach (BlockPos cell in _cells)
            for (int corner = 0; corner < 4; corner++)
            {
                BlockPos start = cell.Relative(first, corner & 1).Relative(second, corner >> 1);
                if (!IsEdge(start, first, second) || visited.Contains(start))
                    continue;
                while (IsEdge(start.Relative(along, -1), first, second))
                    start = start.Relative(along, -1);
                BlockPos end = start;
                while (IsEdge(end, first, second))
                {
                    visited.Add(end);
                    end = end.Relative(along);
                }

                _edges.Add((start - _origin, end - _origin));
            }
    }

    private bool IsEdge(BlockPos corner, Direction first, Direction second)
    {
        bool isOuter = _cells.Contains(corner);
        bool isAcross = _cells.Contains(corner.Relative(first, -1));
        bool isBeyond = _cells.Contains(corner.Relative(second, -1));
        bool isInner = _cells.Contains(corner.Relative(first, -1).Relative(second, -1));
        return isOuter ^ isAcross ^ isBeyond ^ isInner || isOuter == isInner && isAcross == isBeyond &&
            isOuter != isAcross;
    }

    private static void AddFace(BufferBuilder builder, BlockPos pos, Direction side)
    {
        Direction across = AxisMath.Positive(AxisMath.Across(side.Axis, true));
        Direction along = AxisMath.Positive(AxisMath.Across(side.Axis, false));
        float x = pos.X + (side.StepX > 0 ? 1.0f : 0.0f) + side.StepX * Lift;
        float y = pos.Y + (side.StepY > 0 ? 1.0f : 0.0f) + side.StepY * Lift;
        float z = pos.Z + (side.StepZ > 0 ? 1.0f : 0.0f) + side.StepZ * Lift;
        for (int corner = 0; corner < 4; corner++)
        {
            float u = corner is 1 or 2 ? 1.0f : 0.0f;
            float v = corner >> 1;
            builder.VertexUV(x + across.StepX * u + along.StepX * v, y + across.StepY * u + along.StepY * v,
                z + across.StepZ * u + along.StepZ * v, u, v);
        }
    }
}
