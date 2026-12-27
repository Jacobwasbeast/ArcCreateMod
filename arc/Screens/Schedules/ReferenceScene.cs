using ArcCreate.Screens.Boards;
using ArcCreate.Trains.Schedules;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Schedules;

internal sealed class ReferenceScene : BoardScene
{
    private const int InventoryCell = 0;
    private const int ClearButton = 1;
    private const float Cell = 22.0f;
    private const float SmallCell = 20.0f;
    private const float ButtonHeight = 20.0f;
    private const float Gap = 4.0f;

    private readonly BoardInventory _inventory = new(InventoryCell);
    private readonly ItemRequest _request;

    internal ReferenceScene(int pad, UILayer layer, ItemRequest request) : base(pad, layer)
    {
        _request = request;
        FocusOn(InventoryCell, 0);
    }

    public override int GetSceneType() => ScheduleScreens.ItemId;

    public override void Tick()
    {
        base.Tick();
        if (Player.GetMainHandItem().GetItem() is not ScheduleItem)
            NavigateBack();
    }

    public override void UpdateTooltips()
    {
        bool isUsable = Focus.Kind == ClearButton || !BoardInventory.Get(Player, Focus).IsEmpty();
        SetPrompts(isUsable ? StringId.TooltipsSelect : null, null, null);
    }

    protected override void Arrange()
    {
        float cell = IsSmall ? SmallCell : Cell;
        PlacePanel(cell * BoardInventory.Across + Inset * 2.0f,
            Inset * 2.0f + LineHeight * 2.0f + BoardInventory.GetHeight(cell) + Gap + ButtonHeight);
        _inventory.Arrange(Cells, Left, PanelY + Inset + LineHeight, cell);
        Cells.Add(new BoardCell(ClearButton, 0, Left, PanelY + PanelHeight - Inset - ButtonHeight, Right - Left,
            ButtonHeight));
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawLine(painter, L10N.GetString(_request.Setting.TitleKey), Left, PanelY + Inset, Right - Left);
        for (int i = 0; i < Cells.Count; i++)
            if (Cells[i].Kind == InventoryCell)
                BoardInventory.Draw(painter, Pen, Cells[i], IsFocused(Cells[i]), Player);
            else
                DrawButton(painter, Cells[i], L10N.GetString("tooltip.arccreate.gauge_clear"));
        ItemInstance item = Focus.Kind == InventoryCell ? BoardInventory.Get(Player, Focus) : ItemInstance.Empty;
        if (!item.IsEmpty())
            DrawLine(painter, item.GetHoverName(), Left, PanelY + PanelHeight - Inset - ButtonHeight - LineHeight,
                Right - Left, SoftLabel);
    }

    protected override void DrawOver(MenuPainter painter) => DrawFocus(painter, InventoryCell);

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        ItemInstance item = cell.Kind == InventoryCell ? BoardInventory.Get(Player, cell) : ItemInstance.Empty;
        if (press != BoardPress.Use || isHeld || cell.Kind == InventoryCell && item.IsEmpty())
            return;
        Play(SoundEvents.UIPress);
        _request.Setting.Filter.Set(item);
        _request.Draft.NoteEdit();
        NavigateBack();
    }
}
