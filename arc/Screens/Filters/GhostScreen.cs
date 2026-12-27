using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;

namespace ArcCreate.Screens.Filters;

public abstract class GhostScreen<TMenu> : InventoryPanelScreen<TMenu> where TMenu : GhostMenu
{
    protected const string ClearText = "arccreate.filter.clear";
    private const string RemovePrompt = "tooltip.arccreate.remove";
    private const int AcceptPrompt = 0;
    private const int NoSlot = -1;

    private int _origin = NoSlot;
    private bool _showsRemove;

    private protected GhostScreen(TMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
    }

    protected override int OwnSlots => handler.GhostCount;
    protected override SceneSection EndSection => FilterSections.End;

    private bool Removes => IsGhosts(CurrentSection) && playerInventory.Carried.IsEmpty() &&
                            CurrentSlotX >= 0 && CurrentSlotY >= 0 &&
                            handler.GetSlot(GetCurrentIndex(CurrentSection)) is { } slot && slot.HasItem();

    protected virtual bool IsGhosts(SceneSection section) => section == FilterSections.Ghosts;

    public override void Tick()
    {
        base.Tick();
        if (Menu != null && _showsRemove != Removes)
            UpdateMenuTooltips();
    }

    public override void HandleSlotListClicked(SceneSection section, int buttonNum, int quickKeyHeld)
    {
        if (!IsGhosts(section))
        {
            base.HandleSlotListClicked(section, buttonNum, quickKeyHeld);
            return;
        }

        base.SlotClicked(GetCurrentIndex(section), 0, ClickType.Pickup);
        if (OnTouch && _origin != NoSlot && !playerInventory.Carried.IsEmpty())
            base.SlotClicked(_origin, 0, ClickType.Pickup);
    }

    public override void SlotClicked(int slotId, int buttonNum, ClickType clickType)
    {
        if (OnTouch && slotId >= 0 && slotId < handler.GhostCount)
        {
            if (clickType == ClickType.Throw)
                base.SlotClicked(slotId, 0, ClickType.Pickup);
            return;
        }

        _origin = playerInventory.Carried.IsEmpty() && slotId >= 0 ? slotId : NoSlot;
        base.SlotClicked(slotId, buttonNum, clickType);
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        bool isGhost = IsGhosts(section);
        if (IsChoice(section))
            buttonA = ToolTipItem.Select;
        if (!isGhost && (section != FilterSections.Hotbar || CurrentSlotX != playerInventory.Selected))
            return 0;
        buttonA = isGhost && carriedIsItem ? ToolTipItem.Place : ToolTipItem.None;
        buttonX = ToolTipItem.None;
        buttonY = ToolTipItem.None;
        return 0;
    }

    public override void UpdateMenuTooltips()
    {
        base.UpdateMenuTooltips();
        _showsRemove = Menu != null && Removes;
        if (!_showsRemove)
            return;
        var pad = (uint)GetPad();
        ConsoleUIController.Instance.SetTooltipText(pad, AcceptPrompt, RemovePrompt);
        ConsoleUIController.Instance.ShowTooltip(pad, AcceptPrompt, true);
    }
}
