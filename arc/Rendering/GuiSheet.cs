using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Core;

namespace ArcCreate.Rendering;

internal sealed class GuiSheet
{
    private const float SheetSize = 256.0f;
    private const int IconSize = 16;
    private const uint White = 0xFFFFFFFF;

    private readonly string _name;

    private GuiSheet(string name)
    {
        _name = CreateMod.Id + ":textures/gui/" + name + ".png";
    }

    internal static GuiSheet Widgets { get; } = new("widgets");
    internal static GuiSheet Icons { get; } = new("icons");
    internal static GuiSheet Clipboard { get; } = new("clipboard");

    internal static GuiRegion GetIcon(int column, int row)
    {
        return new GuiRegion(column * IconSize, row * IconSize, IconSize, IconSize);
    }

    internal void Draw(MenuPainter painter, GuiRegion region, float x, float y, float scale = 1.0f, float alpha = 1.0f)
    {
        int texture = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, _name);
        painter.Image(texture, x, y, x + region.Width * scale, y + region.Height * scale, region.U / SheetSize,
            region.V / SheetSize, (region.U + region.Width) / SheetSize, (region.V + region.Height) / SheetSize,
            MenuPainter.WithAlpha(White, alpha));
    }
}
