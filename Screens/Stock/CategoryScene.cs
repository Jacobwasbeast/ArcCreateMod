using System;
using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Screens.Boards;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Stock;

internal sealed class CategoryScene : BoardScene
{
    private const string KeyPrefix = "create.gui.stock_ticker.";
    private const string PromptPrefix = "tooltip.arccreate.";
    private const string RemoveMark = "x";
    private const int FilterCell = 0;
    private const int NameField = 1;
    private const int UpButton = 2;
    private const int DownButton = 3;
    private const int RemoveButton = 4;
    private const int InventoryCell = 5;
    private const int MostRows = 5;
    private const int Buttons = 3;
    private const float Cell = 22.0f;
    private const float SmallCell = 20.0f;
    private const float Gap = 4.0f;
    private const float FieldInset = 2.0f;
    private const float ArrowCell = 1.0f;
    private const int ArrowDepth = 4;

    private readonly BoardInventory _inventory = new(InventoryCell);
    private readonly TickerBlockEntity _ticker;
    private readonly BlockPos _pos;
    private int _first;
    private int _rows;
    private int _renamed;
    private float _listY;
    private float _cell;
    private float _inventoryY;

    internal CategoryScene(int pad, UILayer layer, BlockPos pos) : base(pad, layer)
    {
        _pos = pos;
        _ticker = Player.Level.GetBlockEntity(pos) as TickerBlockEntity;
        FocusOn(InventoryCell, BoardInventory.Across);
    }

    private IReadOnlyList<ItemInstance> Categories => _ticker?.Categories ?? Array.Empty<ItemInstance>();

    private int MostFirst => Math.Max(0, Categories.Count - _rows);

    public override int GetSceneType() => StockScreens.CategoriesId;

    public override void Tick()
    {
        base.Tick();
        if (_ticker is not { Removed: false } || !IsInReach(_pos))
            NavigateBack();
    }

    public override void UpdateTooltips()
    {
        switch (Focus.Kind)
        {
            case InventoryCell:
                SetPrompts(HoldsFilter(Focus) ? PromptPrefix + "category_add" : null, null, null);
                break;
            case RemoveButton:
                SetPrompts(PromptPrefix + "stock_remove", null, null);
                break;
            case UpButton:
                SetPrompts(PromptPrefix + "category_up", PromptPrefix + "category_top", null);
                break;
            case DownButton:
                SetPrompts(PromptPrefix + "category_down", PromptPrefix + "category_bottom", null);
                break;
            default:
                SetPrompts(PromptPrefix + "category_rename", null, null);
                break;
        }
    }

    protected override void Arrange()
    {
        _cell = IsSmall ? SmallCell : Cell;
        float width = _cell * BoardInventory.Across;
        float fixedHeight = Inset * 2.0f + LineHeight * 2.0f + Gap + BoardInventory.GetHeight(_cell);
        _rows = Math.Clamp((int)((RoomHeight - fixedHeight) / _cell), 1, MostRows);
        _first = Math.Clamp(_first, 0, MostFirst);
        PlacePanel(width + Inset * 2.0f, fixedHeight + _rows * _cell);
        _listY = PanelY + Inset + LineHeight;
        for (int row = 0; row < _rows && _first + row < Categories.Count; row++)
            AddRow(_first + row, _listY + row * _cell);
        _inventoryY = _listY + _rows * _cell + Gap;
        _inventory.Arrange(Cells, Left, _inventoryY + LineHeight, _cell);
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        float room = Right - Left;
        DrawLine(painter, L10N.GetString(KeyPrefix + "category_editor"), Left, PanelY + Inset, room);
        DrawLine(painter, L10N.GetString("container.inventory"), Left, _inventoryY, room);
        if (Categories.Count == 0)
            DrawHint(painter, room);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i]);
        for (int row = 0; row < _rows && _first + row < Categories.Count; row++)
            Pen.Slot(painter, new BoardCell(FilterCell, _first + row, Left, _listY + row * _cell, _cell, _cell), false,
                Categories[_first + row], BoardPen.NoCount);
    }

    protected override void DrawOver(MenuPainter painter) => DrawFocus(painter, InventoryCell);

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (isHeld || press == BoardPress.Fourth)
            return;
        bool isFar = press == BoardPress.Third;
        switch (cell.Kind)
        {
            case InventoryCell when !isFar && HoldsFilter(cell):
                Edit(CategoryEdit.Put, Categories.Count, cell.Index);
                _first = Categories.Count;
                break;
            case NameField when !isFar:
                _renamed = cell.Index;
                RequestText(NameField, L10N.GetString(KeyPrefix + "category_name"),
                    Categories[cell.Index].GetHoverName(), TickerPackets.LongestName);
                break;
            case UpButton when cell.Index > 0:
                Edit(CategoryEdit.Move, cell.Index, isFar ? 0 : cell.Index - 1);
                break;
            case DownButton when cell.Index < Categories.Count - 1:
                Edit(CategoryEdit.Move, cell.Index, isFar ? Categories.Count - 1 : cell.Index + 1);
                break;
            case RemoveButton when !isFar:
                Edit(CategoryEdit.Remove, cell.Index, 0);
                break;
        }
    }

    protected override void TakeText(int kind, string text) => Send(TickerPackets.WriteName(_pos, _renamed, text));

    protected override void Scroll(int rows) => _first = Math.Clamp(_first + rows, 0, MostFirst);

    protected override void Turn(int pages) => Scroll(pages * _rows);

    protected override bool ScrollPast(BoardCell from, int down)
    {
        if (from.Kind == InventoryCell ||
            (down < 0 ? from.Index > _first || _first == 0 : from.Index < _first + _rows - 1 || _first >= MostFirst))
            return false;
        Scroll(down);
        return true;
    }

    private void AddRow(int category, float y)
    {
        float buttons = Right - Buttons * _cell;
        Cells.Add(new BoardCell(NameField, category, Left + _cell + FieldInset, y + FieldInset,
            buttons - Left - _cell - 2.0f * FieldInset, _cell - 2.0f * FieldInset));
        for (int i = 0; i < Buttons; i++)
            Cells.Add(new BoardCell(UpButton + i, category, buttons + i * _cell + 1.0f, y + 1.0f, _cell - 2.0f,
                _cell - 2.0f));
    }

    private void DrawCell(MenuPainter painter, BoardCell cell)
    {
        switch (cell.Kind)
        {
            case NameField:
                DrawField(painter, cell, Categories[cell.Index].GetHoverName(), "");
                break;
            case UpButton:
                DrawArrow(painter, cell, MenuLegacyArt.ArrowUp, cell.Index > 0);
                break;
            case DownButton:
                DrawArrow(painter, cell, MenuLegacyArt.ArrowDown, cell.Index < Categories.Count - 1);
                break;
            case RemoveButton:
                DrawButton(painter, cell, RemoveMark);
                break;
            case InventoryCell:
                BoardInventory.Draw(painter, Pen, cell, IsFocused(cell), Player, HoldsFilter(cell));
                break;
        }
    }

    private void DrawArrow(MenuPainter painter, BoardCell cell, int direction, bool isEnabled)
    {
        DrawButton(painter, cell, "", isEnabled);
        MenuLegacyArt.ScrollArrow(painter, cell.MiddleX, cell.MiddleY, ArrowCell, ArrowDepth, direction,
            isEnabled ? 1.0f : 0.5f);
    }

    private void DrawHint(MenuPainter painter, float room)
    {
        float y = _listY + Gap;
        foreach (string line in painter.Wrap(L10N.GetString("arccreate.stock.category_hint"), (int)room))
        {
            DrawLine(painter, line, Left, y, room, SoftLabel);
            y += LineHeight;
        }
    }

    private bool HoldsFilter(BoardCell cell) => BoardInventory.Get(Player, cell).GetItem() is FilterItem;

    private void Edit(CategoryEdit edit, int category, int value)
    {
        Send(TickerPackets.WriteEdit(_pos, edit, category, value));
        Play(SoundEvents.UIPress);
    }
}
