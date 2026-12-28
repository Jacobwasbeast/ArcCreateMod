using Arc.Api.ScreenHandler;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Packages.Ports;

public sealed class PortMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int InventoryStart = PortInventory.Slots;
    private const int InventorySize = 27;
    private const int HotbarSize = 9;
    private const double Reach = 8.0;

    internal PortMenu(Inventory inventory, PortBlockEntity port)
    {
        Port = port;
        bool isServer = !inventory.Player.Level.IsClientSide;
        PortInventory contents = isServer ? port.Contents : new PortInventory(port.Collects, null);
        for (int slot = 0; slot < PortInventory.Slots; slot++)
            AddSlot(new PortSlot(contents, slot));
        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new Slot(inventory, slot + HotbarSize, 0, 0));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(new Slot(inventory, slot, 0, 0));
        if (isServer)
            port.CountOpening(1);
    }

    internal PortBlockEntity Port { get; }

    internal static PortMenu Open(Inventory inventory, BlockPos pos)
    {
        return new PortMenu(inventory,
            inventory.Player.Level.GetBlockEntity(pos) as PortBlockEntity ?? new FrogportBlockEntity());
    }

    public ScreenHandlerTypeBase GetHandlerType() => CreatePorts.MenuType;

    public override bool StillValid(Player player)
    {
        BlockPos pos = Port.Pos;
        return player.Level.GetBlockEntity(pos) == Port &&
               player.DistanceToSqr(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5) <= Reach * Reach;
    }

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (!player.Level.IsClientSide)
            Port.CountOpening(-1);
    }

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (!slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        bool isMoved = index < InventoryStart
            ? MoveItemStackTo(stack, InventoryStart, Slots.Count, true, true, true)
            : PackageItem.IsPackage(stack) && MoveItemStackTo(stack, 0, InventoryStart, false, true, true);
        if (!isMoved)
            return ItemInstance.Empty;
        if (stack.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        return before;
    }
}
