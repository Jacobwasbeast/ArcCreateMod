using System;
using System.Collections.Generic;

namespace ArcCreate.Screens.Boards;

internal sealed class BoardCells
{
    internal const int None = -1;
    private const float Tolerance = 0.5f;
    private const float SidewaysCost = 4.0f;

    private readonly List<BoardCell> _cells = new();

    internal int Count => _cells.Count;

    internal BoardCell this[int index] => _cells[index];

    internal void Clear() => _cells.Clear();

    internal void Add(BoardCell cell) => _cells.Add(cell);

    internal int Find(int kind, int index)
    {
        for (int i = 0; i < _cells.Count; i++)
            if (_cells[i].Is(kind, index))
                return i;
        return None;
    }

    internal int FindAt(float x, float y)
    {
        for (int i = 0; i < _cells.Count; i++)
            if (_cells[i].Contains(x, y))
                return i;
        return None;
    }

    internal int FindNearest(BoardCell from)
    {
        int nearest = None;
        float best = float.MaxValue;
        for (int i = 0; i < _cells.Count; i++)
        {
            float x = _cells[i].MiddleX - from.MiddleX;
            float y = _cells[i].MiddleY - from.MiddleY;
            float distance = x * x + y * y;
            if (distance >= best)
                continue;
            best = distance;
            nearest = i;
        }

        return nearest;
    }

    internal int FindNext(BoardCell from, int across, int down)
    {
        int next = None;
        float best = float.MaxValue;
        for (int i = 0; i < _cells.Count; i++)
        {
            BoardCell cell = _cells[i];
            float ahead = across > 0 ? cell.X - from.Right :
                across < 0 ? from.X - cell.Right :
                down > 0 ? cell.Y - from.Bottom : from.Y - cell.Bottom;
            if (ahead < -Tolerance)
                continue;
            float gap = across != 0
                ? Gap(from.Y, from.Bottom, cell.Y, cell.Bottom)
                : Gap(from.X, from.Right, cell.X, cell.Right);
            if (across != 0 && gap > 0.0f)
                continue;
            float offset = across != 0
                ? Math.Abs(cell.MiddleY - from.MiddleY)
                : Math.Abs(cell.MiddleX - from.MiddleX);
            float cost = ahead * SidewaysCost + gap * SidewaysCost + offset;
            if (cost >= best)
                continue;
            best = cost;
            next = i;
        }

        return next;
    }

    private static float Gap(float start, float end, float otherStart, float otherEnd)
    {
        return Math.Max(0.0f, Math.Max(otherStart - end, start - otherEnd) + Tolerance);
    }
}
