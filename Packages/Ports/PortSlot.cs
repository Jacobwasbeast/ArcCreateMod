using ConsolesForever.Items;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Packages.Ports;

internal sealed class PortSlot : Slot
{
    internal PortSlot(PortInventory contents, int index) : base(contents, index, 0, 0)
    {
    }

    public override bool MayPlace(ItemInstance item) => PackageItem.IsPackage(item);
}
