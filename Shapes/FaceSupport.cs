using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Shapes;

internal static class FaceSupport
{
    private const int Pixels = 16;
    private const double Tolerance = 0.01;
    private const uint FullRow = 0xFFFF;
    private const uint CentreRow = 0x0180;
    private const int CentreStart = 7;
    private const int CentreEnd = 9;

    private static readonly AABB s_reach = AABB.NewPermanent(-1.0, -1.0, -1.0, 2.0, 2.0, 2.0);

    [ThreadStatic] private static List<AABB> t_boxes;

    internal static bool IsTopFull(BlockState state) => Find(state, Direction.UP) == BlockFaceShape.Solid;

    internal static BlockFaceShape Find(BlockState state, Direction face)
    {
        List<AABB> boxes = t_boxes ??= new List<AABB>();
        boxes.Clear();
        state.GetBlock().AddCollisionAABBs(state, null, BlockPos.Zero, s_reach, boxes, null, true);
        Span<uint> covered = stackalloc uint[Pixels];
        covered.Clear();
        foreach (AABB box in boxes)
            Cover(covered, box, face);
        boxes.Clear();
        if (IsCovered(covered, 0, Pixels, FullRow))
            return BlockFaceShape.Solid;
        return IsCovered(covered, CentreStart, CentreEnd, CentreRow) ? BlockFaceShape.Center : BlockFaceShape.Undefined;
    }

    private static void Cover(Span<uint> covered, AABB box, Direction face)
    {
        if (!Touches(box, face))
            return;
        bool isAlongX = face.Axis == DirectionAxis.X;
        bool isAlongY = face.Axis == DirectionAxis.Y;
        uint row = Fill(isAlongX ? box.MinZ : box.MinX, isAlongX ? box.MaxZ : box.MaxX);
        uint rows = Fill(isAlongY ? box.MinZ : box.MinY, isAlongY ? box.MaxZ : box.MaxY);
        for (int i = 0; i < Pixels; i++)
            if ((rows >> i & 1) != 0)
                covered[i] |= row;
    }

    private static bool Touches(AABB box, Direction face)
    {
        if (face.Axis == DirectionAxis.X)
            return face.StepX > 0 ? box.MaxX > 1.0 - Tolerance : box.MinX < Tolerance;
        if (face.Axis == DirectionAxis.Y)
            return face.StepY > 0 ? box.MaxY > 1.0 - Tolerance : box.MinY < Tolerance;
        return face.StepZ > 0 ? box.MaxZ > 1.0 - Tolerance : box.MinZ < Tolerance;
    }

    private static uint Fill(double from, double to)
    {
        int start = Math.Max(0, (int)Math.Ceiling((from - Tolerance) * Pixels));
        int end = Math.Min(Pixels, (int)Math.Floor((to + Tolerance) * Pixels));
        return end <= start ? 0 : (1u << end) - (1u << start);
    }

    private static bool IsCovered(Span<uint> covered, int from, int to, uint row)
    {
        for (int i = from; i < to; i++)
            if ((covered[i] & row) != row)
                return false;
        return true;
    }
}
