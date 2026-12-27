using System;
using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Items.Combat;
using ConsolesForever.Items.Materials;
using ConsolesForever.Nbt;
using ConsolesForever.Util.Text;

namespace ArcCreate.Logistics.Filters.Attributes;

internal sealed class ColourKind : AttributeKind
{
    private const char NameEnd = '_';

    internal ColourKind() : base("has_color")
    {
    }

    internal override string GetNameKey(string value) => "color";

    internal override string GetLabel(string value) => L10N.GetString("color.minecraft." + value);

    internal override void FindValues(ItemInstance stack, List<string> values)
    {
        foreach (DyeColor colour in DyeColor.Colors)
            if (Has(stack, colour, colour.GetJavaName()))
                values.Add(colour.GetJavaName());
    }

    internal override Predicate<ItemInstance> MakeTest(string value)
    {
        foreach (DyeColor colour in DyeColor.Colors)
            if (colour.GetJavaName() == value)
                return stack => Has(stack, colour, value);
        return _ => false;
    }

    private static bool Has(ItemInstance stack, DyeColor colour, string name)
    {
        if (DyeItem.GetColor(stack.GetItem()) is { } dye)
            return dye == colour;
        string path = Item.ItemRegistry.GetKey(stack.GetItem()).Path;
        return path.Length > name.Length && path[name.Length] == NameEnd &&
               path.StartsWith(name, StringComparison.Ordinal) || Explodes(stack, colour);
    }

    private static bool Explodes(ItemInstance stack, DyeColor colour)
    {
        if (stack.GetTagElement(FireworksItem.TagExplosion) is CompoundTag star)
            return HasColour(star, colour);
        if (stack.GetTagElement(FireworksItem.TagFireworks) is not CompoundTag rocket)
            return false;
        ListTag explosions = rocket.GetList(FireworksItem.TagExplosions, Tag.TagCompound);
        for (int i = 0; i < explosions.Size(); i++)
            if (HasColour(explosions.GetCompound(i), colour))
                return true;
        return false;
    }

    private static bool HasColour(CompoundTag explosion, DyeColor colour)
    {
        int shade = DyeItem.DyeColors[colour.ItemData];
        return Array.IndexOf(explosion.GetIntArray(FireworksItem.TagEColors), shade) >= 0 ||
               Array.IndexOf(explosion.GetIntArray(FireworksItem.TagEFadecolors), shade) >= 0;
    }
}
