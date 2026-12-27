using System;
using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters.Attributes;

internal abstract class AttributeKind
{
    protected AttributeKind(string id)
    {
        Id = id;
    }

    internal string Id { get; }

    internal virtual string GetNameKey(string value) => Id;

    internal virtual string GetLabel(string value) => value;

    internal abstract void FindValues(ItemInstance stack, List<string> values);

    internal abstract Predicate<ItemInstance> MakeTest(string value);
}
