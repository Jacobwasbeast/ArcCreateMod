using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Stock;

internal sealed class OrderDraft
{
    internal const int MostKinds = 9;

    private readonly List<CountedItem> _items = new();

    internal OrderDraft()
    {
    }

    internal OrderDraft(IReadOnlyList<CountedItem> items)
    {
        foreach (CountedItem item in items)
            if (!item.Stack.IsEmpty())
                _items.Add(item.Copy());
    }

    internal IReadOnlyList<CountedItem> Items => _items;
    internal bool IsEmpty => _items.Count == 0;
    internal bool IsFull => _items.Count >= MostKinds;

    internal CountedItem Find(ItemInstance stack)
    {
        foreach (CountedItem item in _items)
            if (item.Is(stack))
                return item;
        return null;
    }

    internal bool Add(ItemInstance stack, int count, int most)
    {
        CountedItem ordered = Find(stack);
        if (ordered == null)
        {
            if (IsFull)
                return false;
            ItemInstance kind = stack.Copy();
            kind.SetCount(1);
            _items.Add(ordered = new CountedItem(kind, 0));
        }

        int before = ordered.Count;
        ordered.Count = Math.Min(most, before + count);
        return ordered.Count != before;
    }

    internal bool Take(ItemInstance stack, int count)
    {
        if (Find(stack) is not { } ordered)
            return false;
        ordered.Count -= count;
        if (ordered.Count <= 0)
            _items.Remove(ordered);
        return true;
    }

    internal void KeepWithin(StockView stock)
    {
        for (int i = _items.Count - 1; i >= 0; i--)
        {
            CountedItem ordered = _items[i];
            ordered.Count = Math.Min(ordered.Count, stock.CountOf(ordered.Stack));
            if (ordered.Count <= 0)
                _items.RemoveAt(i);
        }
    }

    internal void Clear() => _items.Clear();
}
