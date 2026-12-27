using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Logistics.Filters.Menus;

internal sealed class GhostSlot : Slot
{
    internal GhostSlot(IContainer container, int index) : base(container, index, 0, 0)
    {
    }

    public override bool MayPlace(ItemInstance item) => false;

    public override bool MayPickup(Player player) => false;

    internal void Show(ItemInstance stack)
    {
        ItemInstance sample = ItemInstance.Empty;
        if (!stack.IsEmpty())
        {
            sample = stack.Copy();
            sample.SetCount(1);
        }

        Set(sample);
    }
}
