using System;
using System.Collections.Generic;
using Arc;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class ModKind : AttributeKind
{
    internal ModKind() : base("added_by")
    {
    }

    internal override string GetLabel(string value)
    {
        return ArcLoader.Instance.GetModContainer(value) is { } mod
            ? mod.Metadata.Name
            : Capitalize(value);
    }

    internal override void FindValues(ItemInstance stack, List<string> values) => values.Add(GetMod(stack));

    internal override Predicate<ItemInstance> MakeTest(string value) => stack => GetMod(stack) == value;

    private static string Capitalize(string id)
    {
        return id.Length > 0 && id[0] is >= 'a' and <= 'z' ? (char)(id[0] - 'a' + 'A') + id[1..] : id;
    }

    private static string GetMod(ItemInstance stack) => Item.ItemRegistry.GetKey(stack.GetItem()).NameSpace;
}
