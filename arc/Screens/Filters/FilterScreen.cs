using Arc.Api.Client.Screen;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Platform;

namespace ArcCreate.Screens.Filters;

public abstract class FilterScreen<TMenu> : HandledScreen<TMenu> where TMenu : FilterMenu
{
    protected const float ListX = 451.0f;
    protected const float ListRight = ListX + 9.0f * StageSlot;
    protected const float ButtonHeight = 40.0f;
    protected const float ButtonGap = 6.0f;
    protected const string ClearText = "arccreate.filter.clear";
    private const string RemovePrompt = "tooltip.arccreate.remove";
    private const int AcceptPrompt = 0;
    private const int NoSlot = -1;
    private const float PanelX0 = 425.0f;
    private const float PanelX1 = 854.0f;
    private const float SlideRoom = 50.0f;
    private const float TitleDrop = 18.0f;
    private const float TitleRoom = 50.0f;
    private const float LabelRoom = 34.0f;
    private const float LabelRise = 30.0f;
    private const float HotbarDrop = 139.0f;
    private const float BottomRoom = 71.0f;

    private int _origin = NoSlot;
    private bool _showsRemove;

    private protected FilterScreen(TMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
    }

    protected abstract float BodyHeight { get; }

    protected float BodyY => PanelY0 + TitleRoom;
    protected bool OnTouch => C4JInput.Instance.UsesTouch(PlayerId);

    private float PanelY0 => StageCentreY - (TitleRoom + BodyHeight + LabelRoom + HotbarDrop + BottomRoom) * 0.5f;
    private float ListY => BodyY + BodyHeight + LabelRoom;

    private bool Removes => CurrentSection == FilterSections.Ghosts && playerInventory.Carried.IsEmpty() &&
                            CurrentSlotX >= 0 && CurrentSlotY >= 0 &&
                            handler.GetSlot(GetCurrentIndex(CurrentSection)) is { } slot && slot.HasItem();

    protected abstract void LayoutBody();

    protected abstract void DrawBody(MenuPainter painter);

    protected abstract void PressButton(SceneSection section);

    protected abstract bool IsChoice(SceneSection section);

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            FilterSections.Inventory => handler.GhostCount,
            FilterSections.Hotbar => handler.GhostCount + FilterMenu.InventorySize,
            _ => 0
        };
    }

    public override void Layout()
    {
        ArrangeInventory(PanelX0, PanelY0, PanelX1, ListY + HotbarDrop + BottomRoom, ListY, ListY + HotbarDrop,
            SlideRoom);
        LayoutBody();
        StageInventory(FilterSections.Inventory, FilterSections.Hotbar, ListX, ListY, ListY + HotbarDrop);
    }

    public override void DrawScene(MenuPainter painter)
    {
        DrawInventoryPanel(painter);
        StageLabel(painter, title, ListX, PanelY0 + TitleDrop, ListRight, false);
        DrawBody(painter);
        StageInventoryLabel(painter, ListX, ListY - LabelRise, ListRight);
        DrawSection(painter, FilterSections.Inventory);
        DrawSection(painter, FilterSections.Hotbar);
    }

    public override void Tick()
    {
        base.Tick();
        if (Menu != null && _showsRemove != Removes)
            UpdateMenuTooltips();
    }

    public override void HandleSlotListClicked(SceneSection section, int buttonNum, int quickKeyHeld)
    {
        if (section != FilterSections.Ghosts)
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

    public override void HandleOtherClicked(int pad, SceneSection section, int buttonNum, bool quickKey)
    {
        if (buttonNum == 0 && !quickKey)
            PressButton(section);
    }

    public override uint GetSectionAndSlotInDirection(SceneSection section, TapState direction, ref int slotX,
        ref int slotY)
    {
        if (FindSection(section) is not { } from)
            return base.GetSectionAndSlotInDirection(section, direction, ref slotX, ref slotY);
        var start = new MenuCell(from, CurrentSlotY * from.Columns + CurrentSlotX);
        SectionLayout target = null;
        int targetIndex = 0;
        float best = float.MaxValue;
        foreach (SectionLayout layout in Sections)
        {
            if (layout.Section is < FilterSections.Hotbar or >= FilterSections.End || layout.Section == section)
                continue;
            int count = layout.SlotList ? layout.Columns * layout.Rows : 1;
            for (int index = 0; index < count; index++)
            {
                if (!start.Reaches(new MenuCell(layout, index), direction, out float cost) || cost >= best)
                    continue;
                target = layout;
                targetIndex = index;
                best = cost;
            }
        }

        if (target == null && (from.SlotList || direction is TapState.Up or TapState.Down))
            return base.GetSectionAndSlotInDirection(section, direction, ref slotX, ref slotY);
        slotX = target is { SlotList: true } ? targetIndex % target.Columns : 0;
        slotY = target is { SlotList: true } ? targetIndex / target.Columns : 0;
        return (uint)(target?.Section ?? section);
    }

    public override void SetSectionFocus(SceneSection section, int pad)
    {
        base.SetSectionFocus(section, pad);
        if (IsSectionSlotList(section))
            return;
        HighlightSection = SceneSection.None;
        HighlightSlot = NoSlot;
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        bool isGhost = section == FilterSections.Ghosts;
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

    private protected void Open()
    {
        Initialize(false, PlayerId, handler, true, handler.GhostCount, FilterSections.Hotbar, FilterSections.End,
            false);
    }

    private protected void DrawButton(MenuPainter painter, SceneSection section, string text, bool isEnabled)
    {
        float x0 = 0.0f;
        float y0 = 0.0f;
        float x1 = 0.0f;
        float y1 = 0.0f;
        if (ButtonRect(section, ref x0, ref y0, ref x1, ref y1))
            Art.Button(painter, x0, y0, x1, y1, isEnabled && FindHovered() == section, isEnabled, text, 1.0f);
    }

    private protected SceneSection FindHovered() => OnTouch ? SceneSection.None : CurrentSection;

    private protected void Press(int button)
    {
        Minecraft minecraft = Minecraft.GetInstance();
        handler.ClickMenuButton(minecraft.LocalPlayers[PlayerId], button);
        minecraft.GameModes[PlayerId].HandleInventoryButtonClick(handler.ContainerId, button);
    }
}
