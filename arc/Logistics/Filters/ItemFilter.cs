using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Filters;

internal sealed class ItemFilter
{
    private readonly string _tagName;

    internal ItemFilter(string tagName)
    {
        _tagName = tagName;
    }

    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;

    internal bool Accepts(ItemInstance stack) => Item.IsEmpty() || Item.SameItemIgnoreDurability(stack);

    internal void Set(ItemInstance item)
    {
        Item = item.IsEmpty() ? ItemInstance.Empty : item.Copy();
        if (!Item.IsEmpty())
            Item.SetCount(1);
    }

    internal void Load(CompoundTag tag)
    {
        Item = tag.Contains(_tagName) ? new ItemInstance(tag.GetCompound(_tagName)) : ItemInstance.Empty;
    }

    internal void Save(CompoundTag tag)
    {
        if (!Item.IsEmpty())
            tag.Put(_tagName, Item.Save(new CompoundTag()));
    }
}
