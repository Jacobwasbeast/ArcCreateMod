using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Crafters;

internal sealed class CrafterIntake : SimpleContainer
{
    private readonly CrafterContainer _crafters;
    private readonly IReadOnlyList<CountedItem> _pattern;

    internal CrafterIntake(CrafterContainer crafters, IReadOnlyList<CountedItem> pattern)
        : base("block.create.mechanical_crafter", "", false, (int)crafters.GetContainerSize())
    {
        _crafters = crafters;
        _pattern = pattern;
    }

    public override int GetMaxStackSize() => 1;

    public override ItemInstance GetItem(uint slot) => _crafters.GetItem(slot);

    public override void SetItem(uint slot, ItemInstance item) => _crafters.SetItem(slot, item);

    public override void SetChanged()
    {
    }

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        return slot < _pattern.Count && _pattern[slot].Is(item) && _crafters.CanPlaceItem(slot, item);
    }
}
