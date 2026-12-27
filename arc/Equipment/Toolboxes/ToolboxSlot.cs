using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Equipment.Toolboxes;

internal sealed class ToolboxSlot : Slot
{
    private readonly ToolboxInventory _inventory;

    internal ToolboxSlot(ToolboxInventory inventory, int slot) : base(inventory, slot, 0, 0)
    {
        _inventory = inventory;
    }

    public override bool MayPlace(ItemInstance item) => _inventory.CanPlaceItem(ContainerSlot, item);
}
