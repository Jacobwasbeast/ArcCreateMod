using System.Collections.Generic;
using ConsolesForever.Items;

namespace ArcCreate.Processing;

public sealed class ItemIngredient
{
    private readonly List<Item> _items;
    private readonly ItemInstance _crafting;

    internal ItemIngredient(List<Item> items)
    {
        _items = items;
    }

    internal ItemIngredient(ItemInstance crafting)
    {
        _crafting = crafting;
    }

    internal ItemInstance Example => _crafting ?? new ItemInstance(_items[0]);

    internal bool Accepts(Item item)
    {
        return _items?.Contains(item) ??
               ItemTags.Accepts(Item.GetId(_crafting.GetItem()), _crafting.AuxValue, item);
    }

    internal bool Matches(ItemInstance stack)
    {
        return _items?.Contains(stack.GetItem()) ?? ItemTags.Matches(_crafting, stack);
    }
}
