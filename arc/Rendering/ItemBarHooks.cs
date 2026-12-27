using System;
using Arc;
using ArcCreate.Assemblies;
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

    [Inject("RenderGuiItemDecorations", At.Head)]
    public static void DrawBar(ItemRenderer self, Font font, ItemInstance item, int x, int y, string countText,
        int colour, float alpha, ref CallbackInfo ci)
    {
        if (item.IsEmpty() || item.GetItem() is not IBarredItem barred)
            return;
        GlStateManager.DisableLighting();
        GlStateManager.DisableDepthTest();
        GlStateManager.DisableTexture();
        Tesselator tesselator = Tesselator.GetInstance();
        int strength = (int)MathF.Ceiling(alpha * Opaque);
        self.FillRect(tesselator, x + Left, y + Top, Width, Height, 0, strength);
        self.FillRect(tesselator, x + Left, y + Top, (int)MathF.Round(barred.GetBarFill(item) * Width), 1,
            barred.GetBarColour(item), strength);
        GlStateManager.EnableTexture();
        GlStateManager.EnableLighting();
        GlStateManager.EnableDepthTest();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }
}
