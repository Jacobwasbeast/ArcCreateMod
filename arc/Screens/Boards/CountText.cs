using System;
using System.Globalization;
using ArcCreate.Packages.Orders;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens.Boards;

internal static class CountText
{
    private const string Sheet = "stock_keeper";
    private const string Symbols = "0123456789.kmb+";
    private const int GlyphTop = 177;
    private const int GlyphHeight = 7;
    private const int LongestText = 12;
    private const int Thousand = 1_000;
    private const int TenThousand = 10_000;
    private const int Million = 1_000_000;

    private static readonly int[] s_left = { 48, 54, 60, 66, 72, 78, 84, 90, 96, 102, 108, 112, 118, 126, 132 };
    private static readonly int[] s_width = { 5, 5, 5, 5, 5, 5, 5, 5, 5, 5, 3, 5, 7, 5, 9 };

    internal static void Draw(MenuPainter painter, int count, float right, float bottom)
    {
        Span<char> text = stackalloc char[LongestText];
        int length = Write(count, text);
        float x = right - 1.0f;
        for (int i = 0; i < length; i++)
            x -= s_width[Symbols.IndexOf(text[i])] - 1;
        for (int i = 0; i < length; i++)
        {
            int glyph = Symbols.IndexOf(text[i]);
            GuiSheets.Draw(painter, Sheet, s_left[glyph], GlyphTop, s_width[glyph], GlyphHeight, x,
                bottom - GlyphHeight);
            x += s_width[glyph] - 1;
        }
    }

    private static int Write(int count, Span<char> text)
    {
        if (count >= CountedItem.Endless)
        {
            text[0] = '+';
            return 1;
        }

        int unit = count >= Million ? Million : count >= Thousand ? Thousand : 1;
        (count / unit).TryFormat(text, out int length, default, CultureInfo.InvariantCulture);
        if (unit == 1)
            return length;
        int tenths = count % unit * 10 / unit;
        if (count < TenThousand && tenths > 0)
        {
            text[length++] = '.';
            text[length++] = (char)('0' + tenths);
        }

        text[length++] = unit == Million ? 'm' : 'k';
        return length;
    }
}
