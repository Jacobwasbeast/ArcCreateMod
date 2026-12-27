using ArcCreate.Schematics.Stations;
using ArcCreate.Screens.Filters;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes.Containers;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Schematics;

public abstract class StationScreen<TMenu> : InventoryPanelScreen<TMenu> where TMenu : StationMenu
{
    protected const SceneSection FirstSlot = FilterSections.Ghosts;
    protected const SceneSection FirstButton = FirstSlot + MostSlots;
    private const int MostSlots = 8;
    private const uint BarFill = 0xFF7F8FC8;
    private const float BarEdge = 3.0f;

    private protected StationScreen(TMenu handler, Inventory inventory, string title) : base(handler, inventory,
        title)
    {
    }

    protected override int OwnSlots => handler.StationSlots;

    public override int GetSectionStartOffset(SceneSection section)
    {
        return section >= FirstSlot && section < FirstSlot + OwnSlots
            ? section - FirstSlot
            : base.GetSectionStartOffset(section);
    }

    public override uint OverrideTooltips(SceneSection section, ItemInstance slotItem, bool carriedIsItem,
        bool slotIsItem, bool carriedSameAsSlot, int slotSpace, ref ToolTipItem buttonA, ref ToolTipItem buttonX,
        ref ToolTipItem buttonY, ref ToolTipItem buttonRT, ref ToolTipItem buttonBack, ref ToolTipItem buttonLB,
        ref ToolTipItem buttonRB)
    {
        if (section >= FirstButton && IsChoice(section))
            buttonA = ToolTipItem.Select;
        return 0;
    }

    private protected ItemInstance GetStationItem(int slot) => handler.GetSlot(slot).GetItem();

    private protected void StageStationSlot(int slot, float x, float y)
    {
        StageSlots(FirstSlot + slot, x, y, 1, 1, StageSlot);
    }

    private protected void DrawBar(MenuPainter painter, float x0, float y0, float x1, float y1, float amount,
        string text)
    {
        StageWell(painter, x0, y0, x1, y1, MenuLegacyArt.WellFill);
        float left = x0 + BarEdge;
        float right = left + (x1 - BarEdge - left) * amount;
        if (amount > 0.0f)
            painter.Rect(StageX(left), StageY(y0 + BarEdge), StageX(right), StageY(y1 - BarEdge), BarFill);
        MenuLegacyArt.Label(painter, text, StageX(x0), StageY(y0), StageX(x1), StageY(y1), true, 1.0f,
            MenuLegacyArt.DefaultLabel, 1.0f);
    }
}
