using System.Globalization;
using ArcCreate.Logistics.Filters;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering.Stock.Gauges;

internal static class GaugeLabel
{
    private const string Unknown = "?";
    private const string EndlessText = "\u221e";
    private const string StackMark = "\u25a4";
    private const string PromisedMark = "\u2191";
    private const string Divider = "/";
    private const int PlainColour = unchecked((int)0xFFF1EFE8);
    private const int EnoughColour = unchecked((int)0xFFD7FFA8);
    private const int PromisedColour = unchecked((int)0xFFFFCD75);
    private const int MissingColour = unchecked((int)0xFFFFBFA8);
    private const int DividerColour = unchecked((int)0xFFFFFFFF);
    private const float TextScale = 0.75f;
    private const float Drop = 2.5f;

    internal static void Draw(Font font, GaugePanel panel, FilterSlot slot, float x, float y, float z)
    {
        if (panel.Item.IsEmpty())
            return;
        GaugeStock stock = panel.Stock;
        string mark = panel.Settings.IsByStack ? StackMark : "";
        string stored = stock.IsWaiting ? Unknown
            : stock.Stored >= CountedItem.Endless ? EndlessText
            : Print(stock.Stored / panel.UnitSize) + mark;
        bool isPlain = stock.IsWaiting || !panel.IsActive;
        string target = isPlain ? "" : Print(panel.Settings.Target) + mark;
        string divider = isPlain ? "" : Divider;
        if (!isPlain && stock.Promised != 0)
            stored += PromisedMark;
        int width = font.Width(stored) + font.Width(divider) + font.Width(target);
        SlotCanvas.Open(slot, x, y, z);
        GlStateManager.Translatef(-width * TextScale / 2.0f, Drop, SlotCanvas.AboveItem);
        GlStateManager.Scalef(TextScale, TextScale, TextScale);
        OutlinedText.Draw(font, stored, 0, 0, isPlain ? PlainColour
            : stock.IsEnough ? EnoughColour : stock.IsPromised ? PromisedColour : MissingColour);
        OutlinedText.Draw(font, divider, font.Width(stored), 0, DividerColour);
        OutlinedText.Draw(font, target, font.Width(stored) + font.Width(divider), 0, PlainColour);
        SlotCanvas.Close();
    }

    private static string Print(int number) => number.ToString(CultureInfo.InvariantCulture);
}
