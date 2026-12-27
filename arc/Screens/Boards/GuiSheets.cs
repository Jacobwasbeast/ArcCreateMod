using System.Collections.Generic;
using ConsolesForever.Client.Gui.Components;

namespace ArcCreate.Screens.Boards;

internal static class GuiSheets
{
    internal const float Size = 256.0f;
    private const string Folder = "create/textures/gui/";
    private const uint White = 0xFFFFFFFF;

    private static readonly Dictionary<string, MenuTexture> s_loaded = new();

    internal static void Draw(MenuPainter painter, string sheet, int u, int v, int width, int height, float x, float y,
        uint colour = White)
    {
        MenuTexture texture = Get(sheet);
        if (texture.Ready())
            painter.Image(texture, x, y, x + width, y + height, u / Size, v / Size, (u + width) / Size,
                (v + height) / Size, colour);
    }

    internal static void Stretch(MenuPainter painter, string sheet, int u, int v, int width, int height, float x,
        float y, float room)
    {
        MenuTexture texture = Get(sheet);
        if (texture.Ready())
            painter.Image(texture, x, y, x + width, y + room, u / Size, v / Size, (u + width) / Size,
                (v + height) / Size, White);
    }

    private static MenuTexture Get(string sheet)
    {
        if (s_loaded.TryGetValue(sheet, out MenuTexture texture))
            return texture;
        texture = new MenuTexture();
        var pixels = new MenuPixels();
        if (UIMenuArt.MenuLoadJavaImage(Folder + sheet + ".png", pixels))
            texture.Upload(pixels, false, false);
        s_loaded.Add(sheet, texture);
        return texture;
    }
}
