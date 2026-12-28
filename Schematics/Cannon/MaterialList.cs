using System;
using System.Collections.Generic;
using ArcCreate.Schematics.Requirements;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Cannon;

internal sealed class MaterialList
{
    private readonly Dictionary<Item, int> _used = new();
    private readonly Dictionary<Item, int> _worn = new();
    private readonly Dictionary<Item, int> _stored = new();

    internal bool IsPartial { get; set; }

    internal void Add(ItemRequirement cost)
    {
        foreach (StackRequirement needed in cost.Stacks)
        {
            Dictionary<Item, int> counts = needed.IsWorn ? _worn : _used;
            Item item = needed.Stack.GetItem();
            counts[item] = counts.GetValueOrDefault(item) + needed.Stack.GetCount();
        }
    }

    internal void AddStored(Item item, int count)
    {
        _stored[item] = (int)Math.Min((long)_stored.GetValueOrDefault(item) + count, int.MaxValue);
    }

    internal List<MaterialEntry> GetEntries()
    {
        var entries = new List<MaterialEntry>();
        foreach (Item item in _used.Keys)
            entries.Add(MakeEntry(item));
        foreach (Item item in _worn.Keys)
            if (!_used.ContainsKey(item))
                entries.Add(MakeEntry(item));
        entries.Sort(Compare);
        return entries;
    }

    private MaterialEntry MakeEntry(Item item)
    {
        var stack = new ItemInstance(item);
        int needed = _used.GetValueOrDefault(item);
        if (_worn.TryGetValue(item, out int wear))
            needed += (wear + stack.GetMaxDamage() - 1) / Math.Max(1, stack.GetMaxDamage());
        int missing = Math.Max(0, needed - _stored.GetValueOrDefault(item));
        return new MaterialEntry(stack, stack.GetHoverName(), needed, missing);
    }

    private static int Compare(MaterialEntry first, MaterialEntry second)
    {
        int order = (first.Missing == 0).CompareTo(second.Missing == 0);
        return order != 0 ? order : string.Compare(first.Name, second.Name, StringComparison.OrdinalIgnoreCase);
    }
}
