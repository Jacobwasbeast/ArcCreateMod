using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Packages.Orders;

internal sealed class ItemSummary
{
    private readonly Dictionary<Item, List<CountedItem>> _kinds = new();
    private readonly List<CountedItem> _all = new();
    private bool _isSorted = true;

    internal static ItemSummary Empty { get; } = new();

    internal IReadOnlyList<CountedItem> All => _all;
    internal int Total { get; private set; }
    internal int Links { get; set; }
    internal bool IsEmpty => _all.Count == 0;

    internal IReadOnlyList<CountedItem> ByCount
    {
        get
        {
            if (_isSorted)
                return _all;
            _all.Sort((first, second) => second.Count.CompareTo(first.Count));
            _isSorted = true;
            return _all;
        }
    }

    internal void Add(ItemSummary other)
    {
        foreach (CountedItem item in other._all)
            Add(item.Stack, item.Count);
        Links += other.Links;
    }

    internal void Add(ItemInstance stack) => Add(stack, stack.GetCount());

    internal void Add(ItemInstance stack, int count)
    {
        if (count == 0 || stack.IsEmpty())
            return;
        if (Total < CountedItem.Endless)
            Total += count;
        _isSorted = false;
        if (Find(stack) is { } known)
        {
            if (!known.IsEndless)
                known.Count += count;
            return;
        }

        if (!_kinds.TryGetValue(stack.GetItem(), out List<CountedItem> kinds))
            _kinds.Add(stack.GetItem(), kinds = new List<CountedItem>());
        ItemInstance one = stack.Copy();
        one.SetCount(1);
        var item = new CountedItem(one, count);
        kinds.Add(item);
        _all.Add(item);
    }

    internal bool Erase(ItemInstance stack)
    {
        if (Find(stack) is not { } known)
            return false;
        Total -= known.Count;
        _kinds[stack.GetItem()].Remove(known);
        _all.Remove(known);
        return true;
    }

    internal int CountOf(ItemInstance stack) => Find(stack)?.Count ?? 0;

    internal int CountMatching(Predicate<ItemInstance> accepts)
    {
        int count = 0;
        foreach (CountedItem item in _all)
            if (accepts(item.Stack))
                count = Math.Min(CountedItem.Endless, count + item.Count);
        return count;
    }

    internal ItemSummary Copy()
    {
        var copy = new ItemSummary();
        copy.Add(this);
        return copy;
    }

    private CountedItem Find(ItemInstance stack)
    {
        if (stack.IsEmpty() || !_kinds.TryGetValue(stack.GetItem(), out List<CountedItem> kinds))
            return null;
        foreach (CountedItem item in kinds)
            if (item.Is(stack))
                return item;
        return null;
    }
}
