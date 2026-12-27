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

    private readonly BlockPos _origin;
    private readonly List<(BlockPos From, BlockPos To)> _edges = new();
    private readonly List<(BlockPos Pos, Direction Side)> _faces = new();

    internal ClusterOutline(IReadOnlyCollection<BlockPos> cells, BlockPos origin)
    {
        _origin = origin;
        if (cells.Count == 0)
            return;
        CellGrid grid = CellGrid.Of(cells);
        var surface = new List<BlockPos>();
        foreach (BlockPos cell in cells)
        {
            int faces = _faces.Count;
            foreach (Direction side in Direction.Values)
                if (!grid.Contains(cell.Relative(side)))
                    _faces.Add((cell - origin, side));
            if (_faces.Count > faces)
                surface.Add(cell);
        }

        foreach (DirectionAxis axis in DirectionAxis.Values)
            FindEdges(grid, surface, axis);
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
        DrawAt(context, _origin, color, width, face);
    }

    internal void DrawAt(WorldRenderContext context, BlockPos origin, int color, float width,
        StandaloneTexture face = null)
    {
        if (_faces.Count == 0)
            return;
        using var scope = new OutlineScope(context, origin.X, origin.Y, origin.Z);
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
        AddEdges(builder, width);
        builder.End();
        GlStateManager.EnableTexture();
    }

    internal void AddEdges(BufferBuilder builder, float width)
    {
        foreach ((BlockPos from, BlockPos to) in _edges)
            OutlineBars.Add(builder, from.X, from.Y, from.Z, to.X, to.Y, to.Z, width / 2.0f);
    }

    private void FindEdges(CellGrid grid, List<BlockPos> surface, DirectionAxis axis)
    {
        Direction along = AxisMath.Positive(axis);
        Direction first = AxisMath.Positive(AxisMath.Across(axis, true));
        Direction second = AxisMath.Positive(AxisMath.Across(axis, false));
        CellGrid visited = grid.MakeEmpty();
        foreach (BlockPos cell in surface)
            for (int corner = 0; corner < 4; corner++)
            {
                BlockPos start = cell.Relative(first, corner & 1).Relative(second, corner >> 1);
                if (!IsEdge(grid, start, first, second) || visited.Contains(start))
                    continue;
                while (IsEdge(grid, start.Relative(along, -1), first, second))
                    start = start.Relative(along, -1);
                BlockPos end = start;
                while (IsEdge(grid, end, first, second))
                {
                    visited.Add(end);
                    end = end.Relative(along);
                }

                _edges.Add((start - _origin, end - _origin));
            }
    }

    private static bool IsEdge(CellGrid grid, BlockPos corner, Direction first, Direction second)
    {
        bool isOuter = grid.Contains(corner);
        bool isAcross = grid.Contains(corner.Relative(first, -1));
        bool isBeyond = grid.Contains(corner.Relative(second, -1));
        bool isInner = grid.Contains(corner.Relative(first, -1).Relative(second, -1));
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
