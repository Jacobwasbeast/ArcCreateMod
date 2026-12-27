using System;
using Arc;
using ArcCreate.Assemblies;
using ArcCreate.Equipment;
using ArcCreate.Equipment.Backtanks;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Client.Renderer.Vertex;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

[Mixin(typeof(ItemRenderer))]
public static class ItemBarHooks
{
    private const int Left = 2;
    private const int Top = 13;
    private const int Width = 13;
    private const int Height = 2;
    private const float Opaque = 255.0f;

    [ModifyValue("RenderGuiItemDecorations", "ItemInstance::IsDamaged")]
    public static bool HideWear(bool isDamaged, ItemRenderer self, Font font, ItemInstance item, int x, int y,
        string countText, int colour, float alpha)
    {
        return isDamaged && FindMeasured(item).GetItem() is not IBarredItem;
    }

    [Inject("RenderGuiItemDecorations", At.Head)]
    public static void DrawBar(ItemRenderer self, Font font, ItemInstance item, int x, int y, string countText,
        int colour, float alpha, ref CallbackInfo ci)
    {
        ItemInstance measured = FindMeasured(item);
        if (measured.IsEmpty() || measured.GetItem() is not IBarredItem barred || !barred.HasBar(measured))
            return;
        GlStateManager.DisableLighting();
        GlStateManager.DisableDepthTest();
        GlStateManager.DisableTexture();
        Tesselator tesselator = Tesselator.GetInstance();
        int strength = (int)MathF.Ceiling(alpha * Opaque);
        self.FillRect(tesselator, x + Left, y + Top, Width, Height, 0, strength);
        self.FillRect(tesselator, x + Left, y + Top, (int)MathF.Round(barred.GetBarFill(measured) * Width), 1,
            barred.GetBarColour(measured), strength);
        GlStateManager.EnableTexture();
        GlStateManager.EnableLighting();
        GlStateManager.EnableDepthTest();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }

    private static ItemInstance FindMeasured(ItemInstance item)
    {
        if (item.GetItem() is not IAirTool)
            return item;
        return Minecraft.GetInstance().Player is { } player ? AirTank.FindWorn(player) : ItemInstance.Empty;
    }
}
