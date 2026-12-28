using Arc.Api.ScreenHandler;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Redstone.Controllers;

public sealed class ControllerMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int ClearButton = 0;
    internal const int InventoryStart = LinkedControllerItem.SlotCount;
    internal const int HotbarStart = InventoryStart + InventorySize;
    private const int InventorySize = 27;
    private const int HotbarSize = 9;

    private readonly ItemInstance _controller;
    private readonly SimpleContainer _frequencies = new("Frequencies", LinkedControllerItem.SlotCount);

    internal ControllerMenu(Inventory inventory, ItemInstance controller)
    {
        _controller = controller;
        ItemInstance[] items = LinkedControllerItem.ReadItems(controller);
        for (int slot = 0; slot < items.Length; slot++)
        {
            _frequencies.SetItem((uint)slot, items[slot]);
            AddSlot(new Slot(_frequencies, slot, 0, 0));
        }

        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new Slot(inventory, slot + HotbarSize, 0, 0));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(new Slot(inventory, slot, 0, 0));
    }

    public ScreenHandlerTypeBase GetHandlerType() => CreateControllers.MenuType;

    public override bool StillValid(Player player)
    {
        return player.Level.IsClientSide || player.GetMainHandItem() == _controller;
    }

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (player.Level.IsClientSide)
            return;
        var items = new ItemInstance[LinkedControllerItem.SlotCount];
        for (int slot = 0; slot < items.Length; slot++)
            items[slot] = _frequencies.GetItem((uint)slot);
        LinkedControllerItem.WriteItems(_controller, items);
    }

    public override bool ClickMenuButton(Player player, int id)
    {
        if (id != ClearButton)
            return false;
        for (int slot = 0; slot < InventoryStart; slot++)
            Slots[slot].Set(ItemInstance.Empty);
        return true;
    }

    public override ItemInstance Clicked(int index, int button, ClickType type, Player player)
    {
        if (index < 0 || index >= InventoryStart)
            return IsController(index, button, type, player)
                ? ItemInstance.Empty
                : base.Clicked(index, button, type, player);
        if (type is ClickType.Pickup or ClickType.QuickMove)
            Slots[index].Set(type == ClickType.QuickMove ? ItemInstance.Empty : CopyOne(player.Inventory.Carried));
        return ItemInstance.Empty;
    }

    public override bool CanTakeItemForPickAll(ItemInstance item, Slot slot) => slot.Container != _frequencies;

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        ItemInstance stack = Slots[index].GetItem();
        for (int slot = 0; slot < InventoryStart && !stack.IsEmpty(); slot++)
        {
            if (Slots[slot].HasItem())
                continue;
            Slots[slot].Set(CopyOne(stack));
            break;
        }

        return ItemInstance.Empty;
    }

    private bool IsController(int index, int button, ClickType type, Player player)
    {
        int held = HotbarStart + player.Inventory.Selected;
        return index == held || type == ClickType.Swap && button == player.Inventory.Selected;
    }

    private static ItemInstance CopyOne(ItemInstance stack)
    {
        if (stack.IsEmpty())
            return ItemInstance.Empty;
        ItemInstance copy = stack.Copy();
        copy.SetCount(1);
        return copy;
    }
}
