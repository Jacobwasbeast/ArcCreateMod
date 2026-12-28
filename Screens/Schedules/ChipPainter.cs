using ArcCreate.Screens.Boards;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Schedules;

internal static class ChipPainter
{
    internal const float IconRoom = 16.0f;
    private const float Inset = 5.0f;
    private const float IconInset = 3.0f;
    private const float TextRise = 4.0f;

    internal static void Draw(MenuPainter painter, BoardPen pen, BoardCell cell, string label, ItemInstance icon,
        bool isFocused)
    {
        float x = cell.X + Inset;
        if (!icon.IsEmpty())
        {
            pen.Item(cell with { X = cell.X + IconInset, Width = IconRoom }, icon, BoardPen.NoCount);
            x = cell.X + IconInset + IconRoom + IconInset;
        }

        painter.Text(painter.Trim(label, (int)(cell.Right - Inset - x)), (int)x, (int)(cell.MiddleY - TextRise),
            MenuLegacyArt.ButtonText(isFocused, true), true);
    }
}
