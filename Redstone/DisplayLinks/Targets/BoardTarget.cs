using System;
using System.Collections.Generic;
using ArcCreate.Decoration.Displays;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.DisplayLinks.Targets;

internal sealed class BoardTarget : DisplayTarget
{
    private const float BarShare = 7.0f / 9.0f;

    internal override DisplaySpace Measure(Level level, BlockPos pos)
    {
        if (Find(level, pos) is not { } board)
            return new DisplaySpace(1, 1);
        return new DisplaySpace(board.Lines.Length, board.CountLetters(0))
        {
            GappedColumns = board.CountLetters(1), BarShare = BarShare, BoardWidth = board.Width
        };
    }

    internal override void Write(DisplayContext context, int line, IReadOnlyList<DisplayRow> rows)
    {
        if (Find(context.Level, context.TargetPos) is not { IsRunning: true } board)
            return;
        BlockPos link = context.Link.Pos;
        bool isChanged = false;
        for (int i = 0; i + line < board.Lines.Length; i++)
        {
            DisplayLine shown = board.Lines[i + line];
            if (i == 0)
                DisplayReservations.Reserve(board, line, link);
            else if (shown.IsManual || DisplayReservations.IsReserved(board, i + line, link))
                break;
            if (i < rows.Count)
                isChanged |= shown.Show(rows[i].Layout, rows[i].Texts);
            else if (context.Link.Source.IsSingleLine)
                break;
            else
                isChanged |= shown.Clear();
        }

        if (isChanged)
            board.MarkChanged();
    }

    internal override AABB GetBounds(Level level, BlockPos pos)
    {
        AABB shape = base.GetBounds(level, pos);
        if (Find(level, pos) is not { } board)
            return shape;
        Direction right = DisplayBoardBlock.GetLeft(level.GetBlockState(board.Pos)).GetOpposite();
        AABB first = shape.Move(board.Pos - pos);
        AABB last = first.Move(right.StepX * (board.Width - 1), 1 - board.Height, right.StepZ * (board.Width - 1));
        return AABB.NewTemp(Math.Min(first.MinX, last.MinX), last.MinY, Math.Min(first.MinZ, last.MinZ),
            Math.Max(first.MaxX, last.MaxX), first.MaxY, Math.Max(first.MaxZ, last.MaxZ));
    }

    private static DisplayBoardBlockEntity Find(Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as DisplayBoardBlockEntity)?.FindController();
    }
}
