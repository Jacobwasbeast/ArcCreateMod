using System.Collections.Generic;
using ArcCreate.Equipment.Blueprints;
using ArcCreate.Logistics.Filters.Menus;
using ArcCreate.Rendering;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Menus.Slots;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens;

public sealed class BlueprintScreen : GhostScreen<BlueprintMenu>
{
    private const int GridSize = 3;
    private const float GridWidth = GridSize * StageSlot;
    private const float Centre = GridWidth * 0.5f;
    private const float ArrowX = ListX + GridWidth + 14.0f;
    private const float ArrowWidth = 64.0f;
    private const float ArrowHeight = 45.0f;
    private const float DisplayX = ArrowX + ArrowWidth + 14.0f;
    private const float DisplaySize = 54.0f;
    private const float SecondaryX = DisplayX + DisplaySize + 6.0f;
    private const float ButtonIcon = 32.0f;
    private const string KeyPrefix = "create.crafting_blueprint.";

    private static readonly GuiRegion s_clearIcon = GuiSheet.GetIcon(1, 0);

    private List<HtmlString> _emptyHint;
    private SceneSection _hinted = SceneSection.None;

    internal BlueprintScreen(BlueprintMenu handler, Inventory inventory, string title) : base(handler, inventory, title)
    {
        Open();
    }

    protected override float BodyHeight => GridWidth;

    private float Middle => BodyY + Centre;

    protected override void LayoutBody()
    {
        StageSlots(FilterSections.Ghosts, ListX, BodyY, GridSize, GridSize, StageSlot);
        StageSlots(BlueprintSections.Display, DisplayX, Middle - DisplaySize * 0.5f, 1, 1, DisplaySize);
        StageSlots(BlueprintSections.Secondary, SecondaryX, Middle - StageSlot * 0.5f, 1, 1, StageSlot);
        StageButton(BlueprintSections.Clear, ListRight - ButtonHeight, Middle - ButtonHeight * 0.5f, ListRight,
            Middle + ButtonHeight * 0.5f);
    }

    protected override void DrawBody(MenuPainter painter)
    {
        DrawSection(painter, FilterSections.Ghosts);
        DrawSection(painter, BlueprintSections.Display);
        DrawSection(painter, BlueprintSections.Secondary);
        MenuLegacyArt.CraftArrow(painter, StageX(ArrowX), StageY(Middle - ArrowHeight * 0.5f),
            StageX(ArrowX + ArrowWidth), StageY(Middle + ArrowHeight * 0.5f), 0.0f, 1.0f);
        DrawButton(painter, BlueprintSections.Clear, "", true);
        float size = ButtonIcon * StageScale;
        GuiSheet.Icons.Draw(painter, s_clearIcon, StageX(ListRight - (ButtonHeight + ButtonIcon) * 0.5f),
            StageY(Middle - ButtonIcon * 0.5f), size / s_clearIcon.Width);
    }

    protected override void PressButton(SceneSection section) => Press(GhostMenu.ClearButton);

    protected override bool IsChoice(SceneSection section) => section == BlueprintSections.Clear;

    protected override bool IsGhosts(SceneSection section)
    {
        return section is FilterSections.Ghosts or BlueprintSections.Display or BlueprintSections.Secondary;
    }

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section switch
        {
            BlueprintSections.Display => BlueprintSection.DisplaySlot,
            BlueprintSections.Secondary => BlueprintSection.SecondarySlot,
            _ => base.GetSectionStartOffset(section)
        };
    }

    public override List<HtmlString> GetSectionHoverText(SceneSection section)
    {
        return section == BlueprintSections.Clear
            ? new List<HtmlString> { MakeLine(L10N.GetString(ClearText), MinecraftColour.HTMLColorWhite) }
            : null;
    }

    public override List<HtmlString> GetItemDescription(Slot slot)
    {
        List<HtmlString> lines = base.GetItemDescription(slot);
        if (lines != null && IsGhosts(CurrentSection))
            AddHints(lines, CurrentSection, true);
        return lines;
    }

    public override void SetPointerText(List<HtmlString> description, bool newSlot)
    {
        base.SetPointerText(description ?? FindEmptyHint(), newSlot);
    }

    private List<HtmlString> FindEmptyHint()
    {
        if (!IsGhosts(CurrentSection) || !playerInventory.Carried.IsEmpty())
            return null;
        if (_hinted == CurrentSection)
            return _emptyHint;
        _hinted = CurrentSection;
        _emptyHint = new List<HtmlString>();
        AddHints(_emptyHint, CurrentSection, false);
        return _emptyHint;
    }

    private void AddHints(List<HtmlString> lines, SceneSection section, bool isFilled)
    {
        string name = section switch
        {
            BlueprintSections.Display => "display_slot",
            BlueprintSections.Secondary => "secondary_display_slot",
            _ => "crafting_slot"
        };
        string note = section switch
        {
            BlueprintSections.Display when isFilled => handler.IsInferred ? "inferred" : "manually_assigned",
            BlueprintSections.Secondary when !isFilled => "optional",
            FilterSections.Ghosts when !isFilled => "filter_items_viable",
            _ => null
        };
        lines.Add(MakeLine(L10N.GetString(KeyPrefix + name), MinecraftColour.HTMLColor6));
        if (note != null)
            lines.Add(MakeLine(L10N.GetString(KeyPrefix + note), MinecraftColour.HTMLColor7));
    }

    private static HtmlString MakeLine(string text, MinecraftColour colour)
    {
        return new HtmlString("", colour, false, false, 0) { Text = text };
    }
}
