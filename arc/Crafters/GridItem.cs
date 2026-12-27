using ConsolesForever.Items;

namespace ArcCreate.Crafters;

internal sealed class GridItem
{
    internal GridItem(int x, int y, ItemInstance stack)
    {
        X = x;
        Y = y;
        Stack = stack;
    }

    internal int X { get; }
    internal int Y { get; }
    internal ItemInstance Stack { get; set; }
    internal bool IsMiddle => X == 0 && Y == 0;
}
