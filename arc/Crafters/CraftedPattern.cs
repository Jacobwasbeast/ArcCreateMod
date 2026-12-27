using System;
using ConsolesForever.Items;

namespace ArcCreate.Crafters;

internal sealed class CraftedPattern
{
    private readonly ItemInstance[] _stacks;

    internal CraftedPattern(CrafterGrid grid)
    {
        int minX = int.MaxValue;
        int minY = int.MaxValue;
        int maxX = int.MinValue;
        int maxY = int.MinValue;
        foreach (GridItem item in grid.Items)
        {
            if (item.Stack.IsEmpty())
                continue;
            minX = Math.Min(minX, item.X);
            minY = Math.Min(minY, item.Y);
            maxX = Math.Max(maxX, item.X);
            maxY = Math.Max(maxY, item.Y);
        }

        Width = Math.Max(0, maxX - minX + 1);
        Height = Math.Max(0, maxY - minY + 1);
        _stacks = new ItemInstance[Width * Height];
        Array.Fill(_stacks, ItemInstance.Empty);
        foreach (GridItem item in grid.Items)
            if (!item.Stack.IsEmpty())
                _stacks[item.X - minX + (maxY - item.Y) * Width] = item.Stack;
    }

    internal int Width { get; }
    internal int Height { get; }

    internal ItemInstance GetStack(int column, int row) => _stacks[column + row * Width];
}
