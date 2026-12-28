using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Logistics.Filters.Menus;

public abstract class FilterMenu : GhostMenu
{
    private readonly Inventory _inventory;
    private readonly ItemInstance _filter;

    private protected FilterMenu(Inventory inventory, ItemInstance filter, SimpleContainer ghosts) : base(inventory,
        ghosts)
    {
        _inventory = inventory;
        _filter = filter;
    }

    private protected abstract void Save(ItemInstance filter);

    public override bool StillValid(Player player) => _inventory.GetSelected() == _filter;

    private protected override Slot MakeHotbarSlot(Inventory inventory, int slot)
    {
        return slot == inventory.Selected ? new HeldSlot(inventory, slot) : base.MakeHotbarSlot(inventory, slot);
    }

    private protected override void Save() => Save(_filter);
}
