using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Logistics.Filters.Menus;

public abstract class FilterMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int ClearButton = 0;
    internal const int HotbarSize = 9;
    internal const int InventorySize = 27;

    private readonly Inventory _inventory;
    private readonly ItemInstance _filter;

    private protected FilterMenu(Inventory inventory, ItemInstance filter, SimpleContainer ghosts)
    {
        _inventory = inventory;
        _filter = filter;
        Ghosts = ghosts;
        for (int slot = 0; slot < ghosts.Size; slot++)
            AddSlot(new GhostSlot(ghosts, slot));
        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new Slot(inventory, HotbarSize + slot, 0, 0));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(slot == inventory.Selected ? new HeldSlot(inventory, slot) : new Slot(inventory, slot, 0, 0));
    }

    internal int GhostCount => Ghosts.Size;

    private protected SimpleContainer Ghosts { get; }

    public abstract ScreenHandlerTypeBase GetHandlerType();

    private protected abstract void AddGhost(ItemInstance stack);

    private protected abstract void Clear();

    private protected abstract void Save(ItemInstance filter);

    public override bool StillValid(Player player) => _inventory.GetSelected() == _filter;

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (!player.Level.IsClientSide)
            Save(_filter);
    }

    public override bool ClickMenuButton(Player player, int id)
    {
        if (id != ClearButton)
            return false;
        Clear();
        return true;
    }

    public override ItemInstance Clicked(int index, int button, ClickType type, Player player)
    {
        if (index < 0 || index >= GhostCount || type is ClickType.QuickCraft or ClickType.Clone)
            return base.Clicked(index, button, type, player);
        if (type is ClickType.Pickup or ClickType.QuickMove)
            GetGhost(index).Show(player.Inventory.Carried);
        return ItemInstance.Empty;
    }

    public override bool CanTakeItemForPickAll(ItemInstance item, Slot slot) => slot is not GhostSlot;

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        ItemInstance stack = Slots[index].GetItem();
        if (!stack.IsEmpty())
            AddGhost(stack);
        return ItemInstance.Empty;
    }

    private protected GhostSlot GetGhost(int index) => (GhostSlot)Slots[index];
}
