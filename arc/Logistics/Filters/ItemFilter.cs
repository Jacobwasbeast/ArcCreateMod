using Arc.Api.Transfer;
using ArcCreate.Packages;
using ArcCreate.Processing;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Filters;

internal sealed class ItemFilter
{
    private readonly string _tagName;
    private bool _isEmptied;
    private FluidVariant _fluid;

    internal ItemFilter(string tagName)
    {
        _tagName = tagName;
    }

    internal ItemInstance Item { get; private set; } = ItemInstance.Empty;

    internal bool Accepts(ItemInstance stack)
    {
        return Item.IsEmpty() || Item.SameItemIgnoreDurability(stack) ||
               PackageItem.IsPackage(Item) && PackageItem.IsPackage(stack);
    }

    internal bool Accepts(FluidVariant fluid)
    {
        if (Item.IsEmpty())
            return true;
        if (!_isEmptied)
        {
            _isEmptied = true;
            _fluid = EmptiedItem.Of(Item)?.Fluid;
        }

        return _fluid != null && _fluid.Equals(fluid);
    }

    internal void Set(ItemInstance item)
    {
        Item = item.IsEmpty() ? ItemInstance.Empty : item.Copy();
        if (!Item.IsEmpty())
            Item.SetCount(1);
        _isEmptied = false;
    }

    internal void Load(CompoundTag tag)
    {
        Item = tag.Contains(_tagName) ? new ItemInstance(tag.GetCompound(_tagName)) : ItemInstance.Empty;
        _isEmptied = false;
    }

    internal void Save(CompoundTag tag)
    {
        if (!Item.IsEmpty())
            tag.Put(_tagName, Item.Save(new CompoundTag()));
    }
}
