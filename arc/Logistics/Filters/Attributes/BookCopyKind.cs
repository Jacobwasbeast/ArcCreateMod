using System;
using System.Collections.Generic;
using System.Globalization;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class BookCopyKind : AttributeKind
{
    private const string Prefix = "book_copy_";

    internal BookCopyKind() : base("book_copy")
    {
    }

    internal static bool IsWritten(ItemInstance stack) => stack.GetItem() == Items.WrittenBook && stack.HasTag();

    internal override string GetNameKey(string value)
    {
        return Prefix + value switch
        {
            "0" => "original",
            "1" => "first",
            "2" => "second",
            _ => "tattered"
        };
    }

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        if (IsWritten(stack))
            values.Add(WrittenBookItem.GetGeneration(stack).ToString(CultureInfo.InvariantCulture));
    }

    internal override Predicate<ItemInstance> MakeTest(string value)
    {
        return int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out int generation)
            ? stack => IsWritten(stack) && WrittenBookItem.GetGeneration(stack) == generation
            : _ => false;
    }
}
