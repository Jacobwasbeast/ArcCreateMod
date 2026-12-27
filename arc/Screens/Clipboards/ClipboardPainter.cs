using System;
using System.Collections.Generic;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Rendering;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Keyboard;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Core;
using ConsolesForever.Util.Text;

namespace ArcCreate.Screens.Clipboards;

internal readonly struct ClipboardPainter
{
    internal const float TextX = 14.0f;

    private const uint TextColour = 0xFF311A00;
    private const uint DoneColour = 0xFF31B25D;
    private const uint FaintColour = 0xFF8D7F6B;
    private const uint FocusFill = 0x308D7F6B;
    private const float FocusInset = 2.0f;
    private const float BoxSize = 8.0f;
    private const float ArrowWidth = 23.0f;
    private const float ArrowHeight = 13.0f;
    private const float ArrowV = 192.0f;
    private const float BookSize = 256.0f;
    private const float IconInset = 4.0f;
    private const string NewKey = "arccreate.clipboard.new_entry";

    private static readonly GuiRegion s_address = new(116, 7, 8, 8);
    private static readonly GuiRegion s_doneAddress = new(125, 7, 8, 8);
    private static readonly GuiRegion s_eraseIcon = GuiSheet.GetIcon(4, 7);
    private static readonly HudPainter s_items = new();

    private readonly MenuLegacyArt _art;
    private readonly MenuPainter _painter;
    private readonly ClipboardSheet _sheet;

    internal ClipboardPainter(MenuPainter painter, ClipboardSheet sheet, MenuLegacyArt art)
    {
        _art = art;
        _painter = painter;
        _sheet = sheet;
    }

    internal void DrawEntries(ClipboardPages pages, ClipboardRows rows, float scroll, int focus, int typedRow)
    {
        List<ClipboardEntry> entries = pages.Entries;
        Clip();
        float y = _sheet.ListTop - scroll;
        for (int row = 0; row < entries.Count; row++)
        {
            float height = rows.GetHeight(row);
            if (row == focus)
                DrawFocus(y, height);
            DrawEntry(entries[row], rows[row], y, row == typedRow);
            y += height;
        }

        if (!pages.IsReadOnly && typedRow < 0)
        {
            if (focus == entries.Count)
                DrawFocus(y, ClipboardRows.LineHeight + 3.0f);
            _painter.Text("+ " + L10N.GetString(NewKey), (int)_sheet.ListLeft + 1, (int)y, FaintColour, false);
        }

        _painter.Frame.Unclip();
    }

    internal void DrawFooter(string pageText, bool hasPrevious, bool hasNext, bool isPreviousLit, bool isNextLit)
    {
        if (hasPrevious)
            DrawArrow(_sheet.PreviousX, false, isPreviousLit);
        if (hasNext)
            DrawArrow(_sheet.NextX, true, isNextLit);
        _painter.Centred(pageText, (int)_sheet.Centre, (int)_sheet.ArrowY + 3, FaintColour, false);
    }

    internal void DrawEraseButton(bool isLit, bool isEnabled)
    {
        float x = _sheet.ButtonX;
        float y = _sheet.ButtonY;
        _art.Button(_painter, x, y, x + ClipboardSheet.ButtonSize, y + ClipboardSheet.ButtonSize, isLit, isEnabled, "",
            1.0f);
        GuiSheet.Icons.Draw(_painter, s_eraseIcon, x + IconInset, y + IconInset, 1.0f, isEnabled ? 1.0f : 0.5f);
    }

    internal void DrawMore(bool isAbove, bool isBelow)
    {
        if (isAbove)
            DrawPointer(_sheet.ListTop - 5.0f, 1);
        if (isBelow)
            DrawPointer(_sheet.ListTop + _sheet.ListHeight + 4.0f, -1);
    }

    private void Clip()
    {
        _painter.Frame.Clip((int)_sheet.Left, (int)_sheet.ListTop - 1, (int)_sheet.Right,
            (int)(_sheet.ListTop + _sheet.ListHeight) - 1);
    }

    private void DrawPointer(float y, int direction)
    {
        for (int row = 0; row < 3; row++)
            _painter.Rect(_sheet.Centre - row - 1.0f, y + row * direction, _sheet.Centre + row + 1.0f,
                y + row * direction + 1.0f, FaintColour);
    }

    private void DrawFocus(float y, float height)
    {
        _painter.Rect(_sheet.ListLeft - FocusInset, y - 1.5f, _sheet.ListRight, y + height - 1.5f, FocusFill);
    }

    private void DrawEntry(ClipboardEntry entry, List<string> lines, float y, bool isTyped)
    {
        if (entry.IsAddress && !isTyped)
            GuiSheet.Widgets.Draw(_painter, entry.IsChecked ? s_doneAddress : s_address, _sheet.ListLeft, y);
        else
            DrawBox(y, entry.IsChecked);
        if (!entry.Icon.IsEmpty())
        {
            s_items.BeginItems();
            s_items.DrawItem(entry.Icon, _sheet.ListLeft + TextX - 3.0f, y, 1.0f, false);
            s_items.EndItems();
        }

        float x = _sheet.ListLeft + TextX + ClipboardRows.GetIndent(entry);
        uint colour = !entry.IsChecked ? TextColour : entry.IsAddress ? FaintColour : DoneColour;
        for (int line = 0; line < lines.Count; line++)
            _painter.Text(lines[line], (int)x, (int)(y + line * ClipboardRows.LineHeight), colour, false);
        if (isTyped)
            DrawCaret(lines, x, y);
    }

    private void DrawBox(float y, bool isChecked)
    {
        float x = _sheet.ListLeft;
        uint colour = isChecked ? MenuPainter.WithAlpha(FaintColour, 0.4f) : FaintColour;
        _painter.Rect(x, y, x + BoxSize, y + 1.0f, colour);
        _painter.Rect(x, y + BoxSize - 1.0f, x + BoxSize, y + BoxSize, colour);
        _painter.Rect(x, y + 1.0f, x + 1.0f, y + BoxSize - 1.0f, colour);
        _painter.Rect(x + BoxSize - 1.0f, y + 1.0f, x + BoxSize, y + BoxSize - 1.0f, colour);
        if (!isChecked)
            return;
        for (int step = 0; step < 8; step++)
        {
            float rise = step < 3 ? step + 3.0f : 7.0f - step;
            _painter.Rect(x + 1.0f + step, y + rise, x + 2.0f + step, y + rise + 2.0f, DoneColour);
        }
    }

    private void DrawCaret(List<string> lines, float x, float y)
    {
        int before = KeyboardDock.Caret;
        int line = 0;
        while (line < lines.Count - 1 && before >= lines[line].Length)
            before -= lines[line++].Length;
        float top = y + line * ClipboardRows.LineHeight;
        KeyboardDock.ShowField(_painter, x, top, _sheet.ListRight, top + ClipboardRows.LineHeight);
        KeyboardDock.LightArea(_painter, _sheet.Left, _sheet.Top, _sheet.Right, _sheet.Bottom);
        if (!KeyboardDock.CaretShown())
            return;
        float caret = x + _painter.Width(lines[line][..Math.Min(before, lines[line].Length)]);
        _painter.Rect(caret, top - 1.0f, caret + 1.0f, top + 8.0f, TextColour);
    }

    private void DrawArrow(float x, bool isNext, bool isLit)
    {
        int texture = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed,
            "gui/book.png");
        float u = isLit ? ArrowWidth : 0.0f;
        float v = isNext ? ArrowV : ArrowV + ArrowHeight;
        _painter.Image(texture, x, _sheet.ArrowY, x + ArrowWidth, _sheet.ArrowY + ArrowHeight, u / BookSize,
            v / BookSize, (u + ArrowWidth) / BookSize, (v + ArrowHeight) / BookSize, 0xFFFFFFFF);
    }
}
