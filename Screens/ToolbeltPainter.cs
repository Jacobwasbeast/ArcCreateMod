using ArcCreate.Rendering;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Hud;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcCreate.Screens;

internal sealed class ToolbeltPainter
{
    private const float HalfSlot = 11.0f;
    private const float HalfHighlight = 12.0f;
    private const float HalfItem = 8.0f;
    private const uint Dim = 0x50101010;

    private static readonly GuiRegion s_slot = new(0, 68, 22, 22);
    private static readonly GuiRegion s_empty = new(27, 98, 22, 22);
    private static readonly GuiRegion s_inactive = new(52, 98, 22, 22);
    private static readonly GuiRegion s_highlight = new(27, 67, 24, 24);

    private readonly HudPainter _items = new();

    internal static void DrawDim(MenuPainter painter, MenuFrame frame, float alpha)
    {
        float left = (frame.AreaX - frame.OriginX) / frame.Unit;
        float top = (frame.AreaY - frame.OriginY) / frame.Unit;
        painter.Rect(left, top, left + frame.AreaWidth / frame.Unit, top + frame.AreaHeight / frame.Unit,
            MenuPainter.WithAlpha(Dim, alpha));
    }

    internal static void DrawEmpty(MenuPainter painter, float x, float y, float scale)
    {
        Draw(painter, s_empty, x, y, scale);
    }

    internal static void DrawIcon(MenuPainter painter, GuiRegion icon, float x, float y, float scale, bool isSelected)
    {
        Draw(painter, s_slot, x, y, scale);
        if (isSelected)
            DrawHighlight(painter, x, y, scale);
        GuiSheet.Icons.Draw(painter, icon, x - HalfItem * scale, y - HalfItem * scale, scale);
    }

    internal void DrawItem(MenuPainter painter, ItemInstance item, float x, float y, float scale, bool isActive,
        bool isSelected)
    {
        Draw(painter, isActive ? s_slot : s_inactive, x, y, scale);
        if (isSelected)
            DrawHighlight(painter, x, y, scale);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(x - HalfItem * scale, y - HalfItem * scale, 0.0f);
        GlStateManager.Scalef(scale, scale, 1.0f);
        _items.BeginItems();
        _items.DrawItem(item, 0.0f, 0.0f, 1.0f, false);
        _items.EndItems();
        GlStateManager.PopMatrix();
    }

    private static void DrawHighlight(MenuPainter painter, float x, float y, float scale)
    {
        GuiSheet.Widgets.Draw(painter, s_highlight, x - HalfHighlight * scale, y - HalfHighlight * scale, scale);
    }

    private static void Draw(MenuPainter painter, GuiRegion region, float x, float y, float scale)
    {
        GuiSheet.Widgets.Draw(painter, region, x - HalfSlot * scale, y - HalfSlot * scale, scale);
    }
}
