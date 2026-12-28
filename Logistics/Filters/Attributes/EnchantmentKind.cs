using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Enchantments;
using ConsolesForever.Items.Materials;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class EnchantmentKind : AttributeKind
{
    private const string LevelTag = "lvl";

    internal EnchantmentKind() : base("has_enchant")
    {
    }

    internal static bool HasHighest(ItemInstance stack)
    {
        ListTag entries = stack.GetEnchantmentTags();
        for (int i = 0; entries != null && i < entries.Size(); i++)
        {
            CompoundTag entry = entries.GetCompound(i);
            if (Enchantment.FromTag(entry) is { } enchantment && enchantment.GetMaxLevel() <= entry.GetShort(LevelTag))
                return true;
        }

        return false;
    }

    internal override string GetLabel(string value)
    {
        return Enchantment.ByName(value) is { } enchantment ? L10N.GetString(enchantment.GetDescriptionId()) : value;
    }

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        ListTag entries = GetEntries(stack);
        for (int i = 0; entries != null && i < entries.Size(); i++)
            if (Enchantment.FromTag(entries.GetCompound(i)) is { } enchantment)
                values.Add(Enchantment.EnchantmentRegistry.GetKey(enchantment).ToString());
    }

    internal override Predicate<ItemInstance> MakeTest(string value)
    {
        Enchantment wanted = Enchantment.ByName(value);
        return stack => wanted != null && Has(stack, wanted);
    }

    private static bool Has(ItemInstance stack, Enchantment wanted)
    {
        ListTag entries = GetEntries(stack);
        for (int i = 0; entries != null && i < entries.Size(); i++)
            if (Enchantment.FromTag(entries.GetCompound(i)) == wanted)
                return true;
        return false;
    }

    private static ListTag GetEntries(ItemInstance stack)
    {
        return stack.GetItem() == Items.EnchantedBook
            ? EnchantedBookItem.GetEnchantments(stack)
            : stack.GetEnchantmentTags();
    }
}
