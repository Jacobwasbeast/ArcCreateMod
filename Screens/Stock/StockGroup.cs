using System.Collections.Generic;
using ArcCreate.Packages.Orders;

namespace ArcCreate.Screens.Stock;

internal sealed class StockGroup
{
    internal const int Unsorted = -1;

    internal StockGroup(int category, string name)
    {
        Category = category;
        Name = name;
    }

    internal int Category { get; }
    internal string Name { get; }
    internal bool IsHidden { get; set; }
    internal List<CountedItem> Items { get; } = new();
    internal List<CountedItem> Found { get; } = new();
}
