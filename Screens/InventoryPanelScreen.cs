using Arc.Api.Client.Screen;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus;
using ConsolesForever.Platform;

namespace ArcCreate.Screens;

public abstract class InventoryPanelScreen<TMenu> : HandledScreen<TMenu> where TMenu : AbstractContainerMenu
{
    protected const float ListX = 451.0f;
    protected const float ListRight = ListX + 9.0f * StageSlot;
    protected const float ButtonHeight = 40.0f;
    protected const float ButtonGap = 6.0f;
    private const int InventorySize = 27;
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

    private protected InventoryPanelScreen(TMenu handler, Inventory inventory, string title) : base(handler,
        inventory, title)
    {
    }

    protected abstract float BodyHeight { get; }
    protected abstract int OwnSlots { get; }
    protected abstract SceneSection EndSection { get; }

    protected virtual string PanelTitle => title;
    protected float BodyY => PanelY0 + TitleRoom;
    protected bool OnTouch => C4JInput.Instance.UsesTouch(PlayerId);

    private float PanelY0 => StageCentreY - (TitleRoom + BodyHeight + LabelRoom + HotbarDrop + BottomRoom) * 0.5f;
    private float ListY => BodyY + BodyHeight + LabelRoom;

    protected abstract void LayoutBody();

    protected abstract void DrawBody(MenuPainter painter);

    protected abstract void PressButton(SceneSection section);

    protected abstract bool IsChoice(SceneSection section);

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            FilterSections.Inventory => OwnSlots,
            FilterSections.Hotbar => OwnSlots + InventorySize,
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
        float titleY = PanelY0 + TitleDrop;
        StageLabel(painter, PanelTitle, BackButtonRoom.ClearX(this, ListX, titleY), titleY, ListRight, false);
        DrawBody(painter);
        StageInventoryLabel(painter, ListX, ListY - LabelRise, ListRight);
        DrawSection(painter, FilterSections.Inventory);
        DrawSection(painter, FilterSections.Hotbar);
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
            if (layout.Section < FilterSections.Hotbar || layout.Section >= EndSection || layout.Section == section)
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

    private protected void Open()
    {
        Initialize(false, PlayerId, handler, true, OwnSlots, FilterSections.Hotbar, EndSection, false);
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
