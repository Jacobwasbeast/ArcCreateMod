using System.Globalization;
using ArcCreate.Packages;
using ArcCreate.Packages.Orders;
using ArcCreate.Screens.Boards;
using ArcCreate.Stock.Requesters;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Stock;

internal sealed class RequesterScene : AddressBoardScene
{
    private const string KeyPrefix = "create.gui.redstone_requester.";
    private const string PromptPrefix = "tooltip.arccreate.";
    private const int OrderCell = 0;
    private const int AddressField = 1;
    private const int PartialButton = 2;
    private const int InventoryCell = 3;
    private const int SavedButton = 4;
    private const float Cell = 22.0f;
    private const float SmallCell = 20.0f;
    private const float FieldHeight = 18.0f;
    private const float ButtonHeight = 20.0f;
    private const float Gap = 4.0f;

    private readonly BoardInventory _inventory = new(InventoryCell);
    private readonly RequesterBlockEntity _requester;
    private readonly BlockPos _pos;
    private readonly OrderDraft _order;
    private string _address;
    private bool _allowsPartial;
    private bool _isChanged;
    private float _lineY;
    private float _inventoryY;

    internal RequesterScene(int pad, UILayer layer, BlockPos pos) : base(pad, layer)
    {
        _pos = pos;
        _requester = Player.Level.GetBlockEntity(pos) as RequesterBlockEntity;
        _order = new OrderDraft((_requester?.Order ?? PackageOrder.Empty).Stacks);
        _address = _requester?.Address ?? "";
        _allowsPartial = _requester?.AllowsPartial == true;
        FocusOn(InventoryCell, BoardInventory.Across);
    }

    public override int GetSceneType() => StockScreens.RequesterId;

    public override void Tick()
    {
        base.Tick();
        if (_requester is not { Removed: false } || !IsInReach(_pos))
            NavigateBack();
    }

    public override void Destroy()
    {
        if (_isChanged)
            Send(RequesterPackets.Write(_pos, _order.Items, _address, _allowsPartial));
        base.Destroy();
    }

    public override void UpdateTooltips()
    {
        switch (Focus.Kind)
        {
            case InventoryCell when !BoardInventory.Get(Player, Focus).IsEmpty():
                SetPrompts(PromptPrefix + "stock_add", PromptPrefix + "stock_add_stack", null);
                break;
            case OrderCell when Focus.Index < _order.Items.Count:
                SetPrompts(PromptPrefix + "stock_take", PromptPrefix + "stock_remove", null);
                break;
            case InventoryCell or OrderCell:
                SetPrompts(null, null, null);
                break;
            default:
                SetPrompts(StringId.TooltipsSelect, null, null);
                break;
        }
    }

    protected override void Arrange()
    {
        float cell = IsSmall ? SmallCell : Cell;
        float width = cell * BoardInventory.Across;
        PlacePanel(width + Inset * 2.0f, Inset * 2.0f + LineHeight * 3.0f + cell + Gap * 3.0f + FieldHeight +
            ButtonHeight + BoardInventory.GetHeight(cell));
        float y = PanelY + Inset + LineHeight;
        for (int i = 0; i < OrderDraft.MostKinds; i++)
            Cells.Add(new BoardCell(OrderCell, i, Left + i * cell, y, cell, cell));
        _lineY = y + cell + Gap / 2.0f;
        y = _lineY + LineHeight;
        ArrangeAddress(AddressField, SavedButton, Left, y, width, FieldHeight);
        y += FieldHeight + Gap;
        Cells.Add(new BoardCell(PartialButton, 0, Left, y, width, ButtonHeight));
        _inventoryY = y + ButtonHeight + Gap;
        _inventory.Arrange(Cells, Left, _inventoryY + LineHeight, cell);
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        float room = Right - Left;
        DrawLine(painter, L10N.GetString("block.create.redstone_requester"), Left, PanelY + Inset, room);
        DrawLine(painter, Describe(), Left, _lineY, room, SoftLabel);
        DrawLine(painter, L10N.GetString("container.inventory"), Left, _inventoryY, room);
        for (int i = 0; i < Cells.Count; i++)
            DrawCell(painter, Cells[i]);
    }

    protected override void DrawOver(MenuPainter painter)
    {
        DrawFocus(painter, OrderCell);
        DrawFocus(painter, InventoryCell);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        switch (cell.Kind)
        {
            case InventoryCell when press != BoardPress.Fourth:
                ItemInstance picked = BoardInventory.Get(Player, cell);
                if (!picked.IsEmpty())
                    Change(_order.Add(picked, press == BoardPress.Third ? picked.GetMaxStackSize() : Step,
                        RequesterPackets.MostItems), isHeld);
                break;
            case OrderCell when cell.Index < _order.Items.Count && press != BoardPress.Fourth:
                CountedItem ordered = _order.Items[cell.Index];
                Change(_order.Take(ordered.Stack, press == BoardPress.Third ? ordered.Count : Step), isHeld);
                break;
            case PartialButton when press == BoardPress.Use && !isHeld:
                _allowsPartial = !_allowsPartial;
                _isChanged = true;
                Play(SoundEvents.UIPress);
                break;
            case AddressField when press == BoardPress.Use && !isHeld:
                RequestText(AddressField, L10N.GetString(KeyPrefix + "requester_address"), _address,
                    PackageAddress.Longest);
                break;
            case SavedButton when press == BoardPress.Use && !isHeld:
                TakeText(AddressField, PickSaved(_address));
                break;
        }

        UpdateTooltips();
    }

    protected override void TakeText(int kind, string text)
    {
        _address = text;
        _isChanged = true;
    }

    private void DrawCell(MenuPainter painter, BoardCell cell)
    {
        switch (cell.Kind)
        {
            case OrderCell when cell.Index < _order.Items.Count:
                CountedItem item = _order.Items[cell.Index];
                Pen.Slot(painter, cell, IsFocused(cell), item.Stack, item.Count);
                break;
            case OrderCell:
                Pen.Slot(painter, cell, IsFocused(cell));
                break;
            case AddressField:
                DrawField(painter, cell, _address, L10N.GetString(KeyPrefix + "requester_address"));
                break;
            case SavedButton:
                DrawSaved(painter, cell);
                break;
            case PartialButton:
                DrawButton(painter, cell,
                    L10N.GetString(KeyPrefix + (_allowsPartial ? "allow_partial" : "dont_allow_partial")));
                break;
            case InventoryCell:
                BoardInventory.Draw(painter, Pen, cell, IsFocused(cell), Player);
                break;
        }
    }

    private string Describe()
    {
        if (Focus.Kind == SavedButton)
            return L10N.GetString(SavedKey);
        if (Focus.Kind == OrderCell && Focus.Index < _order.Items.Count)
        {
            CountedItem item = _order.Items[Focus.Index];
            return item.Stack.GetHoverName() + " x" + item.Count.ToString(CultureInfo.InvariantCulture);
        }

        ItemInstance held = Focus.Kind == InventoryCell ? BoardInventory.Get(Player, Focus) : ItemInstance.Empty;
        return held.IsEmpty() ? L10N.GetString("arccreate.stock.pick_items") : held.GetHoverName();
    }

    private void Change(bool isDone, bool isHeld)
    {
        _isChanged |= isDone;
        if (isDone)
            Play(SoundEvents.UIScroll);
        else if (!isHeld)
            Play(SoundEvents.UICraftFail);
    }
}
