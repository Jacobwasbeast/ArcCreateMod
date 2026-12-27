using Arc.Api.ScreenHandler;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Equipment.Toolboxes;

public sealed class ToolboxMenu : AbstractContainerMenu, ITypedScreenHandler
{
    internal const int InventoryStart = ToolboxInventory.Slots;
    internal const int HotbarStart = InventoryStart + InventorySize;
    internal const int LeftStart = 3;
    internal const int RightStart = 4;
    internal const int BottomStart = 5;

    private const int InventorySize = 27;
    private const int HotbarSize = 9;
    private const int HiddenPerCompartment = ToolboxInventory.StacksPerCompartment - 1;
    private const double Reach = 8.0;

    private static readonly int[] s_ring = { 0, 1, 2, 7, 3, 6, 5, 4 };

    private readonly ToolboxInventory _contents;

    internal ToolboxMenu(Inventory inventory, ToolboxBlockEntity toolbox)
    {
        Toolbox = toolbox;
        _contents = toolbox.Inventory;
        foreach (int compartment in s_ring)
            AddSlot(new ToolboxSlot(_contents, ToolboxInventory.GetFirstSlot(compartment)));
        foreach (int compartment in s_ring)
            for (int i = 1; i < ToolboxInventory.StacksPerCompartment; i++)
                AddSlot(new ToolboxSlot(_contents, ToolboxInventory.GetFirstSlot(compartment) + i));
        for (int slot = 0; slot < InventorySize; slot++)
            AddSlot(new Slot(inventory, slot + HotbarSize, 0, 0));
        for (int slot = 0; slot < HotbarSize; slot++)
            AddSlot(new Slot(inventory, slot, 0, 0));
        if (!inventory.Player.Level.IsClientSide)
            toolbox.CountOpening(1);
    }

    internal ToolboxBlockEntity Toolbox { get; }

    internal static ToolboxMenu Open(Inventory inventory, BlockPos pos)
    {
        return new ToolboxMenu(inventory,
            inventory.Player.Level.GetBlockEntity(pos) as ToolboxBlockEntity ?? new ToolboxBlockEntity());
    }

    public ScreenHandlerTypeBase GetHandlerType() => CreateToolboxes.MenuType;

    public override bool StillValid(Player player)
    {
        BlockPos pos = Toolbox.Pos;
        return player.Level.GetBlockEntity(pos) == Toolbox &&
               player.DistanceToSqr(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5) <= Reach * Reach;
    }

    public override void Removed(Player player)
    {
        base.Removed(player);
        if (!player.Level.IsClientSide)
            Toolbox.CountOpening(-1);
    }

    public override ItemInstance Clicked(int index, int button, ClickType type, Player player)
    {
        ItemInstance result = base.Clicked(IsCompartment(index) ? Redirect(index, type, player) : index, button, type,
            player);
        _contents.Settle();
        return result;
    }

    public override bool CanTakeItemForPickAll(ItemInstance item, Slot slot) => slot.Container != _contents;

    public override ItemInstance QuickMoveStack(Player player, int index)
    {
        Slot slot = Slots[index];
        if (!slot.HasItem())
            return ItemInstance.Empty;
        ItemInstance stack = slot.GetItem();
        ItemInstance before = stack.Copy();
        bool moved = index < InventoryStart
            ? MoveItemStackTo(stack, InventoryStart, Slots.Count, true, true, true)
            : ToolboxInventory.CanHold(stack) && Store(stack);
        if (!moved)
            return ItemInstance.Empty;
        if (stack.IsEmpty())
            slot.Set(ItemInstance.Empty);
        else
            slot.SetChanged();
        _contents.Settle();
        return before;
    }

    internal static bool IsCompartment(int index) => index >= 0 && index < ToolboxInventory.Compartments;

    internal static int GetCompartment(int index) => s_ring[index];

    private int Redirect(int index, ClickType type, Player player)
    {
        ItemInstance stored = Slots[index].GetItem();
        ItemInstance carried = player.Inventory.Carried;
        if (type != ClickType.Pickup)
            return index;
        if (carried.IsEmpty() && stored.IsEmpty() && !player.Level.IsClientSide)
            _contents.ClearFilter(GetCompartment(index));
        return !carried.IsEmpty() && !stored.IsEmpty() && ToolboxInventory.CanShare(stored, carried)
            ? ToolboxInventory.Compartments + (index + 1) * HiddenPerCompartment - 1
            : index;
    }

    private bool Store(ItemInstance stack)
    {
        int stored = _contents.Deposit(stack);
        stack.Shrink(stored);
        for (int compartment = 0; compartment < ToolboxInventory.Compartments && !stack.IsEmpty(); compartment++)
        {
            if (!_contents.GetFilter(compartment).IsEmpty())
                continue;
            _contents.SetItem((uint)ToolboxInventory.GetFirstSlot(compartment), stack.Copy());
            stack.SetCount(0);
            stored++;
        }

        return stored > 0;
    }
}
