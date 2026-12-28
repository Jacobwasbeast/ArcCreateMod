using System;
using System.Collections.Generic;

namespace ArcCreate.Rendering.Connected;

internal sealed class TileLayout
{
    private const int Combinations = 256;
    private const int RoofFlat = 5;

    private static readonly int[] s_stairTiles = { 1, 6, 9, 4, 14, 12, 13, 15, 2, 10, 8, 0, 5, 5, 5, 5 };

    private readonly int[] _tiles = new int[Combinations];
    private readonly int[] _used;

    private TileLayout(int grid, Func<TileJoins, int> find, bool hasCorners = false)
    {
        Grid = grid;
        HasCorners = hasCorners;
        var used = new List<int>();
        for (int joins = 0; joins < Combinations; joins++)
        {
            int tile = find((TileJoins)joins);
            _tiles[joins] = used.IndexOf(tile);
            if (_tiles[joins] >= 0)
                continue;
            _tiles[joins] = used.Count;
            used.Add(tile);
        }

        _used = used.ToArray();
    }

    internal static TileLayout Horizontal { get; } =
        new(2, joins => Bit(joins, TileJoins.Right) + 2 * Bit(joins, TileJoins.Left));

    internal static TileLayout Layered { get; } = new(2, FindLayered);

    internal static TileLayout Vertical { get; } =
        new(2, joins => Bit(joins, TileJoins.Up) + 2 * Bit(joins, TileJoins.Down));

    internal static TileLayout Rectangle { get; } = new(4, FindRectangle);
    internal static TileLayout Full { get; } = new(8, FindFull, true);
    internal static TileLayout Roof { get; } = new(4, FindRoof, true);

    internal static TileLayout RoofStair { get; } = new(4, joins => s_stairTiles[
        8 * Bit(joins, TileJoins.Up) + 4 * Bit(joins, TileJoins.Right) + 2 * Bit(joins, TileJoins.Left) +
        Bit(joins, TileJoins.Down)]);

    internal int Grid { get; }
    internal bool HasCorners { get; }
    internal int Count => _used.Length;

    internal int IndexOf(TileJoins joins) => _tiles[(int)joins];

    internal int GetTile(int index) => _used[index];

    private static bool Has(TileJoins joins, TileJoins wanted) => (joins & wanted) == wanted;

    private static int Bit(TileJoins joins, TileJoins wanted) => Has(joins, wanted) ? 1 : 0;

    private static int FindLayered(TileJoins joins)
    {
        if (Has(joins, TileJoins.Right))
            return Has(joins, TileJoins.Left) ? 1 : 2;
        return Has(joins, TileJoins.Left) ? 3 : 0;
    }

    private static int FindRectangle(TileJoins joins)
    {
        bool left = Has(joins, TileJoins.Left);
        bool right = Has(joins, TileJoins.Right);
        bool up = Has(joins, TileJoins.Up);
        bool down = Has(joins, TileJoins.Down);
        int column = left ? right ? 2 : 3 : right ? 1 : 0;
        int row = up ? down ? 1 : 2 : down ? 0 : 3;
        return row * 4 + column;
    }

    private static int FindFull(TileJoins joins)
    {
        int column = Bit(joins, TileJoins.Up) + 2 * Bit(joins, TileJoins.Down);
        int row = Bit(joins, TileJoins.Left) + 2 * Bit(joins, TileJoins.Right);
        int upLeft = Bit(joins, TileJoins.UpLeft);
        int upRight = Bit(joins, TileJoins.UpRight);
        int downLeft = Bit(joins, TileJoins.DownLeft);
        int downRight = Bit(joins, TileJoins.DownRight);
        switch (4 - Bit(joins, TileJoins.Up) - Bit(joins, TileJoins.Down) - Bit(joins, TileJoins.Left) -
                Bit(joins, TileJoins.Right))
        {
            case 0:
                column += upRight + 2 * upLeft;
                row += downLeft + 2 * downRight;
                break;
            case 1:
                if (!Has(joins, TileJoins.Right))
                    MoveToEdge(4, downLeft, upLeft, ref row, ref column);
                else if (!Has(joins, TileJoins.Left))
                    MoveToEdge(5, downRight, upRight, ref row, ref column);
                else if (!Has(joins, TileJoins.Down))
                    MoveToEdge(6, upLeft, upRight, ref row, ref column);
                else
                    MoveToEdge(7, downLeft, downRight, ref row, ref column);
                break;
            case 2:
                if (Has(joins, TileJoins.Up | TileJoins.Left | TileJoins.UpLeft) ||
                    Has(joins, TileJoins.Down | TileJoins.Left | TileJoins.DownLeft) ||
                    Has(joins, TileJoins.Up | TileJoins.Right | TileJoins.UpRight) ||
                    Has(joins, TileJoins.Down | TileJoins.Right | TileJoins.DownRight))
                    column += 3;
                break;
        }

        return row * 8 + column;
    }

    private static void MoveToEdge(int edgeRow, int first, int second, ref int row, ref int column)
    {
        if (first + second == 0)
            return;
        row = edgeRow;
        column = first + 2 * second - 1;
    }

    private static int FindRoof(TileJoins joins)
    {
        bool up = Has(joins, TileJoins.Up);
        bool down = Has(joins, TileJoins.Down);
        bool left = Has(joins, TileJoins.Left);
        bool right = Has(joins, TileJoins.Right);
        bool leftDrops = !left && right && (up || down);
        bool rightDrops = left && !right && (up || down);
        if (up != down && (left || right))
        {
            int row = down ? 0 : 8;
            if (leftDrops)
                return Has(joins, down ? TileJoins.DownRight : TileJoins.UpRight) ? row : RoofFlat;
            if (rightDrops)
                return Has(joins, down ? TileJoins.DownLeft : TileJoins.UpLeft) ? row + 2 : RoofFlat;
            return row + 1;
        }

        if (leftDrops)
            return 4;
        if (rightDrops)
            return 6;
        return up && down && left && right ? FindRoofCorner(joins) : RoofFlat;
    }

    private static int FindRoofCorner(TileJoins joins)
    {
        bool upLeft = Has(joins, TileJoins.UpLeft);
        bool upRight = Has(joins, TileJoins.UpRight);
        bool downLeft = Has(joins, TileJoins.DownLeft);
        bool downRight = Has(joins, TileJoins.DownRight);
        if (downLeft && upRight)
        {
            if (upLeft != downRight)
                return upLeft ? 12 : 15;
            if (!upLeft)
                return 7;
        }

        if (downRight && upLeft)
        {
            if (upRight != downLeft)
                return upRight ? 13 : 14;
            if (!upRight)
                return 11;
        }

        return RoofFlat;
    }
}
