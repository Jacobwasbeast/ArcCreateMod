using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class TraitKind : AttributeKind
{
    private readonly Predicate<ItemInstance> _test;

    internal TraitKind(string id, Predicate<ItemInstance> test) : base(id)
    {
        _test = test;
    }

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        if (_test(stack))
            values.Add("");
    }

    internal override Predicate<ItemInstance> MakeTest(string value) => _test;
}
