using System;
using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Items;
using ConsolesForever.Packs;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class TagKind : AttributeKind
{
    internal TagKind() : base("in_tag")
    {
    }

    internal override string GetLabel(string value) => "#" + value;

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        foreach (string tag in DataTags.ItemTags().Names())
            if (DataTags.IsIn(tag, stack.GetItem()))
                values.Add(tag);
    }

    internal override Predicate<ItemInstance> MakeTest(string value)
    {
        return stack => DataTags.IsIn(value, stack.GetItem());
    }
}
