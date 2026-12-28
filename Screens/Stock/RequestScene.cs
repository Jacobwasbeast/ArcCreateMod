using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Networking;
using ArcCreate.Packages;
using ArcCreate.Packages.Orders;
using ArcCreate.Screens.Boards;
using ArcCreate.Stock.Requesters;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Stock;

internal sealed class RequestScene : AddressBoardScene
{
    private const string KeyPrefix = "create.gui.stock_keeper.";
    private const string OwnPrefix = "arccreate.stock.";
    private const string PromptPrefix = "tooltip.arccreate.";
    private const string LockSheet = "stock_keeper";
    private const int SearchField = 0;
    private const int LockButton = 1;
    private const int StockCell = 2;
    private const int Heading = 3;
    private const int OrderCell = 4;
    private const int AddressField = 5;
    private const int SendButton = 6;
    private const int SavedButton = 7;
    private const int RefreshTicks = 16;
    private const int SentTicks = 40;
    private const int LongestQuery = 50;
    private const int MostRows = 8;
    private const int LockU = 17;
    private const int OpenU = 33;
    private const int LockV = 177;
    private const int LockSize = 13;
    private const float Cell = 22.0f;
    private const float SmallCell = 20.0f;
    private const float FieldHeight = 18.0f;
    private const float ButtonHeight = 20.0f;
    private const float Gap = 4.0f;
    private const float BarRoom = 8.0f;
    private const float BarWidth = 5.0f;
    private const float SendRoom = 14.0f;
    private const float SmallestSend = 66.0f;
    private const float Arrow = 7.0f;
    private const float HeadingX = 12.0f;
    private const uint BarFill = 0xFF373737;
    private const uint BarThumb = 0xFFC6C6C6;
    private const uint Rule = 0xFF8B8B8B;

    private readonly TickerBlockEntity _ticker;
    private readonly BlockPos _pos;
    private readonly StockView _stock;
    private readonly OrderDraft _order = new();
    private readonly bool _mayLock;
    private readonly bool _isProgramming;
    private bool _isLocked;
    private string _address;
    private int _first;
    private int _rows;
    private int _untilRefresh;
    private int _sentTicks;
    private float _cell;
    private float _gridY;
    private float _lineY;
    private float _sendWidth;

    internal RequestScene(int pad, UILayer layer, RequestOpening opening) : base(pad, layer)
    {
        _pos = opening.Pos;
        _mayLock = opening.MayLock;
        _isLocked = opening.IsLocked;
        _ticker = Player.Level.GetBlockEntity(_pos) as TickerBlockEntity;
        _stock = new StockView(_ticker?.GetHidden(Player), ListedItems.Read(Player.GetMainHandItem()));
        _address = _ticker?.Address ?? "";
        _isProgramming = ProgrammedOrder.CanProgram(Player.GetMainHandItem());
        FocusOn(StockCell, 0);
    }

    private string SendLabel => L10N.GetString(_isProgramming ? OwnPrefix + "program" : KeyPrefix + "send");

    private bool CanSend => _stock.IsList ? _stock.Found.Count > 0 : !_order.IsEmpty;

    private float GridWidth => _cell * StockView.Across;

    private int MostFirst => Math.Max(0, _stock.Rows.Count - _rows);

    public override int GetSceneType() => StockScreens.RequestId;

    public override void Tick()
    {
        base.Tick();
        if (_ticker is not { Removed: false } || !IsInReach(_pos))
        {
            NavigateBack();
            return;
        }

        _sentTicks = Math.Max(0, _sentTicks - GameTicks.Elapsed);
        _untilRefresh -= GameTicks.Elapsed;
        if (_untilRefresh > 0)
            return;
        _untilRefresh = RefreshTicks;
        Send(TickerPackets.WriteRefresh(_pos));
    }

    public override void Destroy()
    {
        if (_stock.HasChangedHidden)
            Send(TickerPackets.WriteHidden(_pos, _stock.GetHidden()));
        if (_ticker != null && _address != _ticker.Address)
            Send(TickerPackets.WriteOrder(_pos, PackageOrder.Empty, _address, false));
        base.Destroy();
    }

    public override void UpdateTooltips()
    {
        bool isOrdered = FindFocused() is { } item && _order.Find(item.Stack) != null;
        switch (Focus.Kind)
        {
            case StockCell when _stock.IsList:
                SetPrompts(null, null, null);
                break;
            case StockCell:
                SetPrompts(PromptPrefix + "stock_add", PromptPrefix + "stock_add_stack",
                    isOrdered ? PromptPrefix + "stock_take" : null);
                break;
            case OrderCell when isOrdered:
                SetPrompts(PromptPrefix + "stock_take", PromptPrefix + "stock_remove", null);
                break;
            default:
                SetPrompts(StringId.TooltipsSelect, null, null);
                break;
        }
    }

    internal void Receive(BlockPos pos, PacketByteBuf buffer)
    {
        bool isFirst = !_stock.HasArrived;
        if (pos != _pos || _ticker == null || !_stock.Read(buffer, _ticker.Categories))
            return;
        if (isFirst && !InputBlocked())
            FocusOn(StockCell, _stock.FirstCell);
        _first = Math.Min(_first, MostFirst);
        _order.KeepWithin(_stock);
        UpdateTooltips();
    }

    internal void Dismiss(BlockPos pos)
    {
        if (pos == _pos)
            NavigateBack();
    }

    protected override void Arrange()
    {
        bool isSmall = IsSmall;
        _cell = isSmall ? SmallCell : Cell;
        float top = isSmall ? 0.0f : LineHeight;
        float order = _stock.IsList ? 0.0f : _cell + Gap;
        float fixedHeight = Inset * 2.0f + top + FieldHeight + Gap + LineHeight + Gap + order + ButtonHeight;
        _rows = Math.Clamp((int)((RoomHeight - fixedHeight) / _cell), 1, MostRows);
        _first = Math.Clamp(_first, 0, MostFirst);
        PlacePanel(GridWidth + BarRoom + Inset * 2.0f, fixedHeight + _rows * _cell);
        float y = PanelY + Inset + top;
        float searchRight = Right - (_mayLock ? ButtonHeight + Gap / 2.0f : 0.0f);
        Add(SearchField, 0, Left, y, searchRight - Left, FieldHeight);
        if (_mayLock)
            Add(LockButton, 0, Right - ButtonHeight, y - 1.0f, ButtonHeight, ButtonHeight);
        _gridY = y + FieldHeight + Gap;
        for (int row = 0; row < _rows && _first + row < _stock.Rows.Count; row++)
            AddRow(_first + row, _gridY + row * _cell);
        _lineY = _gridY + _rows * _cell + Gap / 2.0f;
        y = _lineY + LineHeight;
        for (int i = 0; i < StockView.Across && !_stock.IsList; i++)
            Add(OrderCell, i, Left + i * _cell, y, _cell, _cell);
        y += order;
        ArrangeAddress(AddressField, SavedButton, Left, y + 1.0f, Right - Left - _sendWidth - Gap / 2.0f, FieldHeight);
        Add(SendButton, 0, Right - _sendWidth, y, _sendWidth, ButtonHeight);
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        string label = SendLabel;
        _sendWidth = MathF.Max(SmallestSend, painter.Width(label) + SendRoom);
        if (!IsSmall)
            DrawLine(painter, L10N.GetString(KeyPrefix + "title"), Left, PanelY + Inset, GridWidth);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i], label);
        DrawBar(painter);
        if (_stock.Rows.Count == 0)
            DrawEmpty(painter);
        DrawDescription(painter);
    }

    protected override void DrawOver(MenuPainter painter)
    {
        DrawFocus(painter, StockCell);
        DrawFocus(painter, OrderCell);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        switch (cell.Kind)
        {
            case StockCell when !_stock.IsList && _stock.Find(cell.Index) is { } item:
                if (press == BoardPress.Fourth)
                    Take(item.Stack, Step);
                else
                    Put(item, press == BoardPress.Third ? item.Stack.GetMaxStackSize() : Step, isHeld);
                break;
            case OrderCell when cell.Index < _order.Items.Count && press != BoardPress.Fourth:
                CountedItem ordered = _order.Items[cell.Index];
                Take(ordered.Stack, press == BoardPress.Third ? ordered.Count : Step);
                break;
            default:
                if (press == BoardPress.Use && !isHeld)
                    Use(cell);
                break;
        }

        UpdateTooltips();
    }

    protected override void Scroll(int rows) => _first = Math.Clamp(_first + rows, 0, MostFirst);

    protected override void Turn(int pages)
    {
        if (Focus.Kind is not (StockCell or Heading))
            return;
        Scroll(pages * _rows);
        Play(SoundEvents.UIScroll);
    }

    protected override bool ScrollPast(BoardCell from, int down)
    {
        if (from.Kind is not (StockCell or Heading))
            return false;
        int row = from.Kind == Heading ? from.Index : from.Index / StockView.Across;
        if (down < 0 ? row > _first || _first == 0 : row < _first + _rows - 1 || _first >= MostFirst)
            return false;
        Scroll(down);
        return true;
    }

    protected override void WatchText(int kind, string text)
    {
        if (kind == SearchField)
            Search(text);
    }

    protected override void TakeText(int kind, string text)
    {
        if (kind == SearchField)
            Search(text);
        else
            _address = text;
    }

    private void Add(int kind, int index, float x, float y, float width, float height)
    {
        Cells.Add(new BoardCell(kind, index, x, y, width, height));
    }

    private void AddRow(int row, float y)
    {
        if (_stock.Rows[row].IsHeading)
        {
            Add(Heading, row, Left, y, GridWidth, _cell);
            return;
        }

        for (int i = 0; i < StockView.Across; i++)
            Add(StockCell, row * StockView.Across + i, Left + i * _cell, y, _cell, _cell);
    }

    private void DrawCell(MenuPainter painter, BoardCell cell, string sendLabel)
    {
        switch (cell.Kind)
        {
            case SearchField:
                DrawField(painter, cell, _stock.Query, L10N.GetString(KeyPrefix + "search_items"));
                break;
            case LockButton:
                DrawButton(painter, cell, "");
                GuiSheets.Draw(painter, LockSheet, _isLocked ? LockU : OpenU, LockV, LockSize, LockSize,
                    cell.MiddleX - LockSize / 2.0f, cell.MiddleY - LockSize / 2.0f - 0.5f);
                break;
            case Heading:
                DrawHeading(painter, cell, _stock.Rows[cell.Index].Group);
                break;
            case StockCell:
                DrawItem(painter, cell, _stock.Find(cell.Index));
                break;
            case OrderCell:
                DrawItem(painter, cell, cell.Index < _order.Items.Count ? _order.Items[cell.Index] : null);
                break;
            case AddressField:
                DrawField(painter, cell, _address, L10N.GetString(KeyPrefix + "package_address"));
                break;
            case SavedButton:
                DrawSaved(painter, cell);
                break;
            case SendButton:
                DrawButton(painter, cell, sendLabel, CanSend);
                break;
        }
    }

    private void DrawItem(MenuPainter painter, BoardCell cell, CountedItem item)
    {
        Pen.Slot(painter, cell, IsFocused(cell), item?.Stack ?? ItemInstance.Empty, item?.Count ?? BoardPen.NoCount);
    }

    private void DrawHeading(MenuPainter painter, BoardCell cell, StockGroup group)
    {
        uint colour = IsFocused(cell) ? MenuLegacyArt.Text : MenuLegacyArt.DefaultLabel;
        float y = cell.MiddleY + 1.0f;
        for (int i = 0; i <= (int)(Arrow / 2.0f); i++)
        {
            if (group.IsHidden)
                painter.Rect(cell.X + 2.0f + i, y - 4.0f + i, cell.X + 3.0f + i, y + 3.0f - i, colour);
            else
                painter.Rect(cell.X + 1.0f + i, y - 2.0f + i, cell.X + 1.0f + Arrow - i, y - 1.0f + i, colour);
        }

        DrawLine(painter, group.Name, cell.X + HeadingX, y - TextRise, cell.Width - HeadingX, colour);
        float from = cell.X + HeadingX + painter.Width(group.Name) + Gap;
        if (from < cell.Right)
            painter.Rect(from, y, cell.Right, y + 1.0f, Rule);
    }

    private void DrawBar(MenuPainter painter)
    {
        if (MostFirst == 0)
            return;
        float height = _rows * _cell;
        float x = Right - BarWidth;
        float thumb = MathF.Max(BarWidth, height * _rows / _stock.Rows.Count);
        float y = _gridY + (height - thumb) * _first / MostFirst;
        painter.Rect(x, _gridY, Right, _gridY + height, BarFill);
        painter.Rect(x + 1.0f, y + 1.0f, Right - 1.0f, y + thumb - 1.0f, BarThumb);
    }

    private void DrawEmpty(MenuPainter painter)
    {
        string key = !_stock.HasArrived ? "checking_stocks" :
            _stock.Links == 0 ? "no_packagers_linked" :
            _stock.IsEmpty ? "inventories_empty" :
            _stock.IsList && _stock.Found.Count == 0 ? "schematic_list.no_results" : "no_search_results";
        painter.Centred(L10N.GetString(KeyPrefix + key), (int)(Left + GridWidth / 2.0f),
            (int)(_gridY + _rows * _cell / 2.0f - TextRise), MenuLegacyArt.DefaultLabel, false);
    }

    private void DrawDescription(MenuPainter painter)
    {
        if (_sentTicks > 0)
        {
            DrawLine(painter, L10N.GetString(KeyPrefix + "request_sent"), Left, _lineY, GridWidth);
            return;
        }

        if (Focus.Kind == LockButton)
        {
            DrawLine(painter, L10N.GetString(KeyPrefix + (_isLocked ? "network_locked" : "network_open")), Left,
                _lineY, GridWidth);
            return;
        }

        if (Focus.Kind == SavedButton)
        {
            DrawLine(painter, L10N.GetString(SavedKey), Left, _lineY, GridWidth);
            return;
        }

        if (FindFocused() is not { } item)
        {
            DrawLine(painter, L10N.GetString(OwnPrefix + (_stock.IsList ? "send_list" : "order")), Left, _lineY,
                GridWidth);
            return;
        }

        int stock = _stock.CountOf(item.Stack);
        string amount = stock >= CountedItem.Endless
            ? L10N.GetString(OwnPrefix + "endless")
            : Fill(OwnPrefix + "in_stock", stock.ToString("N0", CultureInfo.InvariantCulture));
        float width = painter.Width(amount);
        DrawLine(painter, item.Stack.GetHoverName(), Left, _lineY, GridWidth - width - Gap);
        DrawLine(painter, amount, Left + GridWidth - width, _lineY, width + 1.0f, SoftLabel);
    }

    private CountedItem FindFocused()
    {
        return Focus.Kind switch
        {
            StockCell => _stock.Find(Focus.Index),
            OrderCell when Focus.Index < _order.Items.Count => _order.Items[Focus.Index],
            _ => null
        };
    }

    private void Put(CountedItem item, int count, bool isHeld)
    {
        if (_order.Add(item.Stack, count, item.Count))
            Play(SoundEvents.UIScroll);
        else if (!isHeld)
            Play(SoundEvents.UICraftFail);
    }

    private void Take(ItemInstance stack, int count)
    {
        if (_order.Take(stack, count))
            Play(SoundEvents.UIScroll);
    }

    private void Use(BoardCell cell)
    {
        switch (cell.Kind)
        {
            case SearchField:
                RequestText(SearchField, L10N.GetString(KeyPrefix + "search_items"), _stock.Query, LongestQuery);
                break;
            case LockButton:
                _isLocked = !_isLocked;
                Send(TickerPackets.WriteLock(_pos, _isLocked));
                Play(SoundEvents.UIPress);
                break;
            case Heading:
                _stock.Toggle(_stock.Rows[cell.Index].Group);
                Play(SoundEvents.UIPress);
                break;
            case AddressField:
                RequestText(AddressField, L10N.GetString(KeyPrefix + "package_address"), _address,
                    PackageAddress.Longest);
                break;
            case SavedButton:
                _address = PickSaved(_address);
                break;
            case SendButton when CanSend:
                SendOrder();
                break;
        }
    }

    private void SendOrder()
    {
        Play(SoundEvents.UIPress);
        if (!Send(TickerPackets.WriteOrder(_pos, PackageOrder.OfItems(_stock.IsList ? _stock.Found : _order.Items),
                _address, _isProgramming)))
            return;
        if (_isProgramming || _stock.IsList)
        {
            NavigateBack();
            return;
        }

        _order.Clear();
        _sentTicks = SentTicks;
        _untilRefresh = 0;
    }

    private void Search(string query)
    {
        if (query == _stock.Query)
            return;
        _stock.Query = query;
        _first = 0;
    }
}
