using System;
using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Outlines;

internal sealed class CellGrid
{
    private readonly BlockPos _corner;
    private readonly int _width;
    private readonly int _height;
    private readonly int _length;
    private readonly bool[] _cells;

    private CellGrid(BlockPos corner, int width, int height, int length)
    {
        _corner = corner;
        _width = width;
        _height = height;
        _length = length;
        _cells = new bool[width * height * length];
    }

    internal static CellGrid Of(IReadOnlyCollection<BlockPos> cells)
    {
        var low = new BlockPos(int.MaxValue, int.MaxValue, int.MaxValue);
        var high = new BlockPos(int.MinValue, int.MinValue, int.MinValue);
        foreach (BlockPos cell in cells)
        {
            low = new BlockPos(Math.Min(low.X, cell.X), Math.Min(low.Y, cell.Y), Math.Min(low.Z, cell.Z));
            high = new BlockPos(Math.Max(high.X, cell.X), Math.Max(high.Y, cell.Y), Math.Max(high.Z, cell.Z));
        }

        var grid = new CellGrid(low, high.X - low.X + 2, high.Y - low.Y + 2, high.Z - low.Z + 2);
        foreach (BlockPos cell in cells)
            grid.Add(cell);
        return grid;
    }

    internal CellGrid MakeEmpty() => new(_corner, _width, _height, _length);

    internal void Add(BlockPos cell) => _cells[GetIndex(cell)] = true;

    internal bool Contains(BlockPos cell)
    {
        return cell.X >= _corner.X && cell.X < _corner.X + _width && cell.Y >= _corner.Y &&
               cell.Y < _corner.Y + _height && cell.Z >= _corner.Z && cell.Z < _corner.Z + _length &&
               _cells[GetIndex(cell)];
    }

    private int GetIndex(BlockPos cell)
    {
        return ((cell.X - _corner.X) * _height + cell.Y - _corner.Y) * _length + cell.Z - _corner.Z;
    }
}
