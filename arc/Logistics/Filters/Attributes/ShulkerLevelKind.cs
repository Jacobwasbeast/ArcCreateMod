using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class ShulkerLevelKind : AttributeKind
{
    private const string NameKey = "shulker_level";
    private const string Empty = "empty";
    private const string Partial = "partial";
    private const string Full = "full";
    private const string ItemsTag = "Items";
    private const string LootTag = "LootTable";
    private const int Slots = 27;

    internal ShulkerLevelKind() : base("shulker_fill_level")
    {
    }

    internal override string GetNameKey(string value) => NameKey;

    internal override string GetLabel(string value)
    {
        return L10N.GetString(ItemAttribute.TextPrefix + NameKey + "." + value);
    }

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        if (GetLevel(stack) is { } level)
            values.Add(level);
    }

    internal override Predicate<ItemInstance> MakeTest(string value) => stack => GetLevel(stack) == value;

    private static string GetLevel(ItemInstance stack)
    {
        if (!Item.IsShulkerBox(stack.GetItem()))
            return null;
        if (stack.GetTagElement(BlockItem.BlockEntityTag) is not CompoundTag data)
            return Empty;
        if (data.Contains(LootTag))
            return null;
        ListTag entries = data.GetList(ItemsTag, Tag.TagCompound);
        if (entries.IsEmpty())
            return Empty;
        int full = 0;
        for (int i = 0; i < entries.Size(); i++)
        {
            var stored = new ItemInstance(entries.GetCompound(i));
            if (!stored.IsEmpty() && stored.GetCount() == stored.GetMaxStackSize())
                full++;
        }

        return full == Slots ? Full : Partial;
    }
}
