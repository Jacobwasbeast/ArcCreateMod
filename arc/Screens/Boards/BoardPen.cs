using System.Collections.Generic;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Boards;

internal sealed class BoardPen
{
    internal const int NoCount = -1;
    private const float ItemSize = 16.0f;
    private const float CountInset = 1.0f;

    private static readonly HudPainter s_items = new();

    private readonly List<(ItemInstance Item, int Count, BoardCell Cell, float Opacity)> _items = new();

    internal void Slot(MenuPainter painter, BoardCell cell, bool isFocused)
    {
        MenuLegacyArt.Slot(painter, cell.X, cell.Y, cell.Width, isFocused, 1.0f);
    }

    internal void Slot(MenuPainter painter, BoardCell cell, bool isFocused, ItemInstance item, int count,
        float opacity = 1.0f)
    {
        Slot(painter, cell, isFocused);
        Item(cell, item, count, opacity);
    }

    internal void Item(BoardCell cell, ItemInstance item, int count, float opacity = 1.0f)
    {
        if (!item.IsEmpty())
            _items.Add((item, count, cell, opacity));
    }

    internal void DrawItems()
    {
        if (_items.Count == 0)
            return;
        s_items.BeginItems();
        foreach ((ItemInstance item, _, BoardCell cell, float opacity) in _items)
            s_items.DrawItem(item, cell.MiddleX - ItemSize / 2.0f, cell.MiddleY - ItemSize / 2.0f, opacity, false);
        s_items.EndItems();
    }

    internal void DrawCounts(MenuPainter painter)
    {
        foreach ((_, int count, BoardCell cell, _) in _items)
            if (count != NoCount)
                CountText.Draw(painter, count, cell.Right - CountInset, cell.Bottom - CountInset);
        _items.Clear();
    }
}
