using ArcCreate.Contraptions.Storage;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Equipment.Toolboxes;

internal sealed class ToolboxMount : ItemMount
{
    private const string InventoryTag = "Inventory";

    internal ToolboxMount() : base(ToolboxInventory.Slots)
    {
    }

    internal override void Load(CompoundTag data, NonNullList<ItemInstance> items)
    {
        ContainerHelper.LoadAllItems(data.GetCompound(InventoryTag), items);
    }

    internal override void Save(CompoundTag data, NonNullList<ItemInstance> items)
    {
        ContainerHelper.SaveAllItems(data.GetCompound(InventoryTag), items);
    }

    internal override bool CanPlace(CompoundTag data, IContainer items, int slot, ItemInstance stack)
    {
        if (!ToolboxInventory.CanHold(stack))
            return false;
        int compartment = slot / ToolboxInventory.StacksPerCompartment;
        ItemInstance filter = ToolboxInventory.ReadFilter(data.GetCompound(InventoryTag), compartment);
        for (int i = 0; i < ToolboxInventory.StacksPerCompartment && filter.IsEmpty(); i++)
            filter = items.GetItem((uint)(ToolboxInventory.GetFirstSlot(compartment) + i));
        return filter.IsEmpty() || ToolboxInventory.CanShare(filter, stack);
    }
}
