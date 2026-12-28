using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class TextKind : AttributeKind
{
    private readonly Func<ItemInstance, string> _read;

    internal TextKind(string id, Func<ItemInstance, string> read) : base(id)
    {
        _read = read;
    }

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        string text = _read(stack);
        if (text.Length > 0)
            values.Add(text);
    }

    internal override Predicate<ItemInstance> MakeTest(string value) => stack => _read(stack) == value;
}
