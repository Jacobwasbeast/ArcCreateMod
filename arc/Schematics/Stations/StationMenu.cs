using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Schematics.Stations;

public abstract class StationMenu : AbstractContainerMenu, ITypedScreenHandler
{
    private const int HotbarSize = 9;
    private const int InventorySize = 27;

    private readonly StationBlockEntity _station;

    private protected StationMenu(Inventory inventory, StationBlockEntity station)
    {
        _station = station;
        IContainer items = station.Level is { IsClientSide: false }
            ? station
            : new SimpleContainer("", station.SlotCount);
        for (int slot = 0; slot < station.SlotCount; slot++)
            AddSlot(new StationSlot(station, items, slot));
        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new Slot(inventory, HotbarSize + slot, 0, 0));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(new Slot(inventory, slot, 0, 0));
    }

    internal int StationSlots => _station.SlotCount;

    public abstract ScreenHandlerTypeBase GetHandlerType();

    public override bool StillValid(Player player) => player.Level.IsClientSide || _station.StillValid(player);

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (!slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        bool isMoved = index < StationSlots
            ? slot.MayPickup(player) && MoveItemStackTo(stack, StationSlots, Slots.Count, true, true, true)
            : MoveToStation(stack);
        if (!isMoved)
            return ItemInstance.Empty;
        if (stack.GetCount() == 0)
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        return before;
    }

    private bool MoveToStation(ItemInstance stack)
    {
        for (int slot = 0; slot < StationSlots; slot++)
            if (Slots[slot].MayPlace(stack) && MoveItemStackTo(stack, slot, slot + 1, false, true, true))
                return true;
        return false;
    }
}
