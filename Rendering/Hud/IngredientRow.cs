using System;
using System.Globalization;
using Arc.Api.Client.Rendering;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Hud;

internal struct IngredientRow
{
    internal const int Pitch = 21;
    private const int CrosshairRoom = 10;
    private const int ItemInset = 3;
    private const int CountRight = 20;
    private const int CountTop = 12;
    private const int Rise = 30;
    private const uint Gold = 0xFFFFAA00;
    private const uint White = 0xFFFFFFFF;

    private static readonly GuiRegion s_plain = new(0, 68, 22, 22);
    private static readonly GuiRegion s_held = new(0, 46, 22, 22);

    private readonly HudDrawContext _context;

    internal IngredientRow(HudDrawContext context, int width)
    {
        _context = context;
        X = (context.ScaledWidth - width) / 2;
        int belowCrosshair = Math.Min(context.ScaledHeight / 2 + CrosshairRoom, context.StatusTop - Pitch);
        Y = Math.Max(context.StatusTop - Rise, belowCrosshair);
    }

    internal int X { get; private set; }
    internal int Y { get; }

    internal void AddHeld(ItemInstance stack)
    {
        DrawSlot(s_held);
        DrawStack(stack, stack.GetCount(), stack.GetCount() > 1, White);
        X += Pitch;
    }

    internal void AddMissing(ItemInstance shown, int count)
    {
        DrawSlot(s_plain);
        DrawStack(shown, count, true, Gold);
        X += Pitch;
    }

    internal void AddPicture(GuiRegion picture, int left, int top, int width)
    {
        GuiSheet.Widgets.Draw(_context.GetPainter(), picture, X + left, Y + top, 1.0f, _context.Opacity);
        X += width;
    }

    internal void AddResult(ItemInstance stack, GuiRegion? frame)
    {
        if (frame is { } region)
            AddPicture(region, -1, -1, 0);
        else
            DrawSlot(s_plain);
        DrawStack(stack, stack.GetCount(), stack.GetCount() > 1, White);
        X += Pitch;
    }

    private void DrawSlot(GuiRegion slot)
    {
        GuiSheet.Widgets.Draw(_context.GetPainter(), slot, X, Y, 1.0f, _context.Opacity);
    }

    private void DrawStack(ItemInstance stack, int count, bool showsCount, uint colour)
    {
        _context.DrawItem(stack, X + ItemInset, Y + ItemInset);
        if (!showsCount)
            return;
        MenuPainter painter = _context.GetPainter();
        string text = count.ToString(CultureInfo.InvariantCulture);
        painter.Text(text, X + CountRight - painter.Width(text), Y + CountTop, colour, true);
    }
}
