using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Logistics.Filters.Menus;

internal sealed class HeldSlot : Slot
{
    internal HeldSlot(Inventory inventory, int index) : base(inventory, index, 0, 0)
    {
    }

    public override bool MayPlace(ItemInstance item) => false;

    public override bool MayPickup(Player player) => false;
}
