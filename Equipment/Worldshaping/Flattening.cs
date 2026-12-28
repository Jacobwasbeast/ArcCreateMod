using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Liquids;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Equipment.Worldshaping;

internal sealed class Flattening
{
    private const int Empty = int.MinValue;
    private const int Buried = int.MaxValue;
    private const int EdgeStep = 2;
    private const int Reach = 2;
    private const int LongestMove = 1000;

    private static readonly float[,] s_weights =
    {
        { 0.003765f, 0.015019f, 0.023792f, 0.015019f, 0.003765f },
        { 0.015019f, 0.059912f, 0.094907f, 0.059912f, 0.015019f },
        { 0.023792f, 0.094907f, 0.150342f, 0.094907f, 0.023792f },
        { 0.015019f, 0.059912f, 0.094907f, 0.059912f, 0.015019f },
        { 0.003765f, 0.015019f, 0.023792f, 0.015019f, 0.003765f }
    };

    private readonly Level _level;
    private readonly Direction _facing;
    private readonly Dictionary<(int, int), int> _heights = new();
    private readonly List<BlockPos> _surfaces = new();
    private int _lowest = int.MaxValue;
    private int _highest = int.MinValue;
    private int _firstColumn = int.MaxValue;
    private int _lastColumn = int.MinValue;
    private int _firstRow = int.MaxValue;
    private int _lastRow = int.MinValue;

    private Flattening(Level level, Direction facing)
    {
        _level = level;
        _facing = facing;
    }

    private int Step => _facing.AxisDirection.Step;

    internal static void Apply(Level level, List<BlockPos> positions, Direction facing)
    {
        var flattening = new Flattening(level, facing);
        foreach (BlockPos pos in positions)
            flattening.Measure(pos);
        if (flattening._surfaces.Count > 0)
            flattening.Move();
    }

    private void Measure(BlockPos pos)
    {
        (int Column, int Row) place = GetPlace(pos);
        _firstColumn = Math.Min(_firstColumn, place.Column);
        _lastColumn = Math.Max(_lastColumn, place.Column);
        _firstRow = Math.Min(_firstRow, place.Row);
        _lastRow = Math.Max(_lastRow, place.Row);
        bool isKnown = _heights.TryGetValue(place, out int height);
        if (ShaperTool.IsReplaceable(_level, pos))
        {
            if (!isKnown)
                _heights.Add(place, Empty);
            return;
        }

        BlockPos surface = pos.Relative(_facing);
        if (!ShaperTool.IsReplaceable(_level, surface))
        {
            if (!isKnown || height == Empty)
                _heights[place] = Buried;
            return;
        }

        _surfaces.Add(surface);
        int along = GetAlong(surface);
        if (isKnown && height is not (Buried or Empty) && height * Step >= along * Step)
            return;
        _heights[place] = along;
        _lowest = Math.Min(_lowest, along);
        _highest = Math.Max(_highest, along);
    }

    private void Move()
    {
        int[,] smooth = Smooth(FillHeights());
        foreach (BlockPos surface in _surfaces)
        {
            (int column, int row) = GetPlace(surface);
            Move(surface, GetAlong(surface) * Step, smooth[column - _firstColumn, row - _firstRow] * Step);
        }
    }

    private int[,] FillHeights()
    {
        var heights = new int[_lastColumn - _firstColumn + 1, _lastRow - _firstRow + 1];
        for (int column = 0; column < heights.GetLength(0); column++)
            for (int row = 0; row < heights.GetLength(1); row++)
                heights[column, row] =
                    !_heights.TryGetValue((_firstColumn + column, _firstRow + row), out int height) ? Empty :
                    height == Buried ? Step == 1 ? _highest + EdgeStep : _lowest - EdgeStep :
                    height == Empty ? Step == 1 ? _lowest - EdgeStep : _highest + EdgeStep : height;
        return heights;
    }

    private static int[,] Smooth(int[,] heights)
    {
        var smooth = new int[heights.GetLength(0), heights.GetLength(1)];
        for (int column = 0; column < heights.GetLength(0); column++)
            for (int row = 0; row < heights.GetLength(1); row++)
            {
                int own = heights[column, row];
                float sum = 0.0f;
                for (int x = -Reach; x <= Reach; x++)
                    for (int y = -Reach; y <= Reach; y++)
                    {
                        bool isInside = column + x >= 0 && column + x < heights.GetLength(0) && row + y >= 0 &&
                                        row + y < heights.GetLength(1) && heights[column + x, row + y] != Empty;
                        sum += s_weights[x + Reach, y + Reach] * (isInside ? heights[column + x, row + y] : own);
                    }

                smooth[column, row] = Mth.Floor(sum + 0.5f);
            }

        return smooth;
    }

    private void Move(BlockPos surface, int from, int to)
    {
        BlockState state = _level.GetBlockState(surface);
        bool isLiquid = state.GetBlock() is LiquidBlock;
        int left = LongestMove;
        for (; from > to && left > 0; from--, left--)
        {
            BlockPos below = surface.Relative(_facing.GetOpposite());
            _level.SetBlockAndUpdate(below, state);
            _level.SetBlockAndUpdate(surface, isLiquid ? state : Blocks.Air.DefaultBlockState);
            surface = below;
        }

        for (; from < to && left > 0; from++, left--)
        {
            BlockPos above = surface.Relative(_facing);
            if (!isLiquid)
                _level.SetBlockAndUpdate(above, state);
            _level.SetBlockAndUpdate(surface, _level.GetBlockState(surface.Relative(_facing.GetOpposite())));
            surface = above;
        }
    }

    private int GetAlong(BlockPos pos) => AxisMath.Along(_facing.Axis, pos);

    private (int Column, int Row) GetPlace(BlockPos pos)
    {
        if (_facing.Axis == DirectionAxis.X)
            return (pos.Z, pos.Y);
        return _facing.Axis == DirectionAxis.Y ? (pos.X, pos.Z) : (pos.X, pos.Y);
    }
}
