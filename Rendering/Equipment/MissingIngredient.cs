using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal readonly struct MissingIngredient
{
    private readonly List<ItemInstance> _examples;

    internal MissingIngredient(ItemInstance stack)
    {
        Stack = stack;
        _examples = null;
        if (stack.GetItem() is ListFilterItem && new ListFilter(stack) is { Denies: false } filter)
            _examples = filter.FindEntries();
    }

    internal ItemInstance Stack { get; }

    internal ItemInstance GetExample(int step)
    {
        return _examples is { Count: > 0 } ? _examples[step % _examples.Count] : Stack;
    }
}
