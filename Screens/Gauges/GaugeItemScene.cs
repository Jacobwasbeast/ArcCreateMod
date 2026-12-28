using ArcCreate.Screens.Boards;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Gauges;

internal sealed class GaugeItemScene : BoardScene
{
    private const string TitleKey = "create.gui.factory_panel.place_item_to_monitor";
    private const string MonitorPrompt = "tooltip.arccreate.gauge_monitor";
    private const int InventoryCell = 0;
    private const float Cell = 22.0f;

    private readonly BoardInventory _inventory = new(InventoryCell);
    private readonly GaugePlace _place;

    internal GaugeItemScene(int pad, UILayer layer, GaugePanel panel) : base(pad, layer)
    {
        _place = panel.Place;
        FocusOn(InventoryCell, 0);
    }

    public override int GetSceneType() => GaugeScreens.ItemId;

    public override void Tick()
    {
        base.Tick();
        if (!IsInReach(_place.Pos) || GaugePanel.Find(Player.Level, _place) == null)
            NavigateBack();
    }

    public override void UpdateTooltips()
    {
        SetPrompts(BoardInventory.Get(Player, Focus).IsEmpty() ? null : MonitorPrompt, null, null);
    }

    protected override void Arrange()
    {
        PlacePanel(Cell * BoardInventory.Across + Inset * 2.0f,
            Inset * 2.0f + LineHeight * 2.0f + BoardInventory.GetHeight(Cell));
        _inventory.Arrange(Cells, Left, PanelY + Inset + LineHeight, Cell);
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawLine(painter, L10N.GetString(TitleKey), Left, PanelY + Inset, Right - Left);
        for (int i = 0; i < Cells.Count; i++)
            BoardInventory.Draw(painter, Pen, Cells[i], IsFocused(Cells[i]), Player);
        ItemInstance item = BoardInventory.Get(Player, Focus);
        if (!item.IsEmpty())
            DrawLine(painter, item.GetHoverName(), Left, PanelY + PanelHeight - Inset - LineHeight + TextRise,
                Right - Left, SoftLabel);
    }

    protected override void DrawOver(MenuPainter painter) => DrawFocus(painter, InventoryCell);

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (press != BoardPress.Use || isHeld || cell.Kind != InventoryCell ||
            BoardInventory.Get(Player, cell).IsEmpty())
            return;
        Play(SoundEvents.UIPress);
        Send(GaugePackets.WriteItem(_place, cell.Index));
        NavigateBack();
    }
}
