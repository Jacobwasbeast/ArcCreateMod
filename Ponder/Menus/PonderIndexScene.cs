using System;
using System.Collections.Generic;
using ArcCreate.Screens.Boards;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Items;
using ConsolesForever.Platform;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Ponder.Menus;

internal sealed class PonderIndexScene : BoardScene
{
    private const int TagCell = 0;
    private const int ItemCell = 1;
    private const float WidestPanel = 500.0f;
    private const float TagShare = 0.42f;
    private const float SmallTagWidth = 24.0f;
    private const float TitleRoom = 16.0f;
    private const float RowHeight = 21.0f;
    private const float RowGap = 1.0f;
    private const float SlotSize = 22.0f;
    private const float Gap = 6.0f;
    private const float IconRoom = 20.0f;
    private const float NameRoom = 14.0f;
    private const float ArrowCellSize = 1.5f;
    private const int ArrowDepth = 4;
    private const float ArrowRise = 4.0f;
    private const float UnknownOpacity = 0.4f;

    private readonly List<string> _description = new();
    private readonly List<ItemInstance> _items = new();
    private readonly List<string> _names = new();
    private readonly List<bool> _isKnown = new();
    private readonly ItemInstance[] _icons;
    private int _tag;
    private int _first;
    private int _describedWidth;

    internal PonderIndexScene(int pad, UILayer layer, string item) : base(pad, layer)
    {
        IReadOnlyList<PonderTag> tags = PonderTags.All;
        _icons = new ItemInstance[tags.Count];
        for (int i = tags.Count - 1; i >= 0; i--)
        {
            _icons[i] = new ItemInstance(Item.ByRegistryName(tags[i].Icon));
            if (item != null && Contains(tags[i], item))
                _tag = i;
        }

        ShowTag(_tag);
        FocusOn(TagCell, _tag);
    }

    private PonderTag Tag => PonderTags.All[_tag];
    private float ListTop => PanelY + Inset + TitleRoom;
    private float ListBottom => PanelY + PanelHeight - Inset;
    private int Rows => (int)((ListBottom - ListTop) / RowHeight);
    private int MostFirst => Math.Max(0, PonderTags.All.Count - Rows);
    private float TagWidth => IsSmall ? SmallTagWidth : MathF.Floor((PanelWidth - 2.0f * Inset) * TagShare);
    private float GridLeft => Left + TagWidth + Gap;
    private float GridTop => ListTop + LineHeight * (_description.Count + (IsSmall ? 1 : 0)) + Gap;
    private int Columns => Math.Max(1, (int)((Right - GridLeft) / SlotSize));

    public override int GetSceneType() => PonderScreens.IndexId;

    public override void UpdateTooltips()
    {
        bool isOpenable = Focus.Kind == ItemCell && Focus.Index < _isKnown.Count && _isKnown[Focus.Index];
        bool isTouch = C4JInput.Instance.UsesTouch(PlayerId);
        SetPrompts(isOpenable ? StringId.TooltipsSelect : null, null, null,
            isTouch ? null : TooltipsComponent.GlyphOnly, isTouch ? null : "tooltip.arccreate.ponder_group");
    }

    protected override void Arrange()
    {
        PlacePanel(MathF.Min(Frame.Width - 2.0f * CompactMargin, WidestPanel), RoomHeight);
        if (Focus.Kind == TagCell && Focus.Index != _tag)
            ShowTag(Focus.Index);
        _first = Math.Clamp(_first, 0, MostFirst);
        for (int i = _first; i < Math.Min(PonderTags.All.Count, _first + Rows); i++)
            Cells.Add(new BoardCell(TagCell, i, Left, ListTop + (i - _first) * RowHeight, TagWidth,
                RowHeight - RowGap));
        Describe((int)(Right - GridLeft));
        for (int i = 0; i < _items.Count; i++)
            Cells.Add(new BoardCell(ItemCell, i, GridLeft + i % Columns * SlotSize,
                GridTop + i / Columns * SlotSize, SlotSize - RowGap, SlotSize - RowGap));
    }

    protected override void DrawBoard(MenuPainter painter)
    {
        DrawLine(painter, L10N.GetString("arccreate.ponder.index"), Left, PanelY + Inset, Right - Left);
        for (int i = 0; i < Cells.Count; i++)
        {
            BoardCell cell = Cells[i];
            if (cell.Kind == TagCell)
                DrawTag(painter, cell);
            else
                Pen.Slot(painter, cell, IsFocused(cell), _items[cell.Index], BoardPen.NoCount,
                    _isKnown[cell.Index] ? 1.0f : UnknownOpacity);
        }

        DrawArrows(painter);
        float y = ListTop;
        if (IsSmall)
        {
            DrawLine(painter, L10N.GetString(Tag.TitleKey), GridLeft, y, Right - GridLeft);
            y += LineHeight;
        }

        foreach (string line in _description)
        {
            DrawLine(painter, line, GridLeft, y, Right - GridLeft, SoftLabel);
            y += LineHeight;
        }

        if (Focus.Kind == ItemCell && Focus.Index < _items.Count)
            DrawLine(painter, _items[Focus.Index].GetHoverName(), GridLeft, ListBottom - NameRoom + TextRise,
                Right - GridLeft);
    }

    protected override void Press(BoardCell cell, BoardPress press, bool isHeld)
    {
        if (isHeld || press != BoardPress.Use || cell.Kind != ItemCell || !_isKnown[cell.Index])
            return;
        Play(SoundEvents.UIPress);
        PonderScreens.OpenFromIndex(PlayerId, _names[cell.Index]);
    }

    protected override void Turn(int pages)
    {
        int next = Math.Clamp(_tag + pages, 0, PonderTags.All.Count - 1);
        if (next == _tag)
            return;
        ShowTag(next);
        Enter(TagCell, next);
    }

    protected override bool Nudge(BoardCell cell, int steps)
    {
        if (cell.Kind == TagCell && steps > 0 && _items.Count > 0)
            Enter(ItemCell, 0);
        else if (cell.Kind == ItemCell && steps < 0 && cell.Index % Columns == 0)
            Enter(TagCell, _tag);
        else
            return false;
        return true;
    }

    protected override bool CanMove(BoardCell from, BoardCell to) => from.Kind == to.Kind;

    protected override void Scroll(int rows) => _first = Math.Clamp(_first + rows, 0, MostFirst);

    protected override bool ScrollPast(BoardCell from, int down)
    {
        if (from.Kind != TagCell ||
            (down < 0 ? from.Index > _first || _first == 0 : from.Index < _first + Rows - 1 || _first >= MostFirst))
            return false;
        Scroll(down);
        return true;
    }

    private static bool Contains(PonderTag tag, string item)
    {
        foreach (string other in tag.Items)
            if (other == item)
                return true;
        return false;
    }

    private void Enter(int kind, int index)
    {
        Play(SoundEvents.UIFocus);
        FocusOn(kind, index);
        _first = Math.Clamp(_first, _tag - Rows + 1, _tag);
        UpdateTooltips();
    }

    private void ShowTag(int tag)
    {
        _tag = tag;
        _describedWidth = 0;
        _items.Clear();
        _names.Clear();
        _isKnown.Clear();
        foreach (string name in Tag.Items)
        {
            if (Item.ByRegistryName(name) is not { } item)
                continue;
            _items.Add(new ItemInstance(item));
            _names.Add(name);
            _isKnown.Add(PonderBook.Has(name));
        }
    }

    private void Describe(int width)
    {
        if (_describedWidth == width)
            return;
        _describedWidth = width;
        _description.Clear();
        WrappedText.Write(L10N.GetString(Tag.DescriptionKey), width, _description);
    }

    private void DrawTag(MenuPainter painter, BoardCell cell)
    {
        PonderTag tag = PonderTags.All[cell.Index];
        List.Art.ButtonFace(painter, cell.X, cell.Y, cell.Right, cell.Bottom, cell.Index == _tag, 1.0f);
        Pen.Item(cell with { Width = IconRoom + Gap / 2.0f }, _icons[cell.Index], BoardPen.NoCount);
        if (!IsSmall)
            painter.Text(painter.Trim(L10N.GetString(tag.TitleKey), (int)(cell.Width - IconRoom - Gap)),
                (int)(cell.X + IconRoom + Gap / 2.0f), (int)(cell.MiddleY - TextRise),
                MenuLegacyArt.ButtonText(cell.Index == _tag, true), true);
    }

    private void DrawArrows(MenuPainter painter)
    {
        float x = Left + TagWidth / 2.0f;
        if (_first > 0)
            MenuLegacyArt.ScrollArrow(painter, x, ListTop - ArrowRise, ArrowCellSize, ArrowDepth, MenuLegacyArt.ArrowUp,
                1.0f);
        if (_first < MostFirst)
            MenuLegacyArt.ScrollArrow(painter, x, ListTop + Rows * RowHeight + ArrowRise, ArrowCellSize, ArrowDepth,
                MenuLegacyArt.ArrowDown, 1.0f);
    }
}
