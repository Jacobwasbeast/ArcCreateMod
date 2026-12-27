using Arc;
using ArcCreate.Equipment.Cannons;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Items;

namespace ArcCreate.Hooks;

[Mixin(typeof(ItemRenderer))]
public static class AmmoIconHooks
{
    private const float Size = 0.5f;
    private const int Drop = 8;

    [Inject("RenderGuiItemDecorations", At.Tail, ExpectedMatches = 1)]
    public static void DrawAmmo(ItemRenderer self, Font font, ItemInstance item, int x, int y, string countText,
        int colour, float alpha, ref CallbackInfo ci)
    {
        if (item.GetItem() != CreateCannons.Cannon || Minecraft.GetInstance().Player is not { } player)
            return;
        ItemInstance ammo = PotatoCannonItem.FindAmmo(player);
        if (ammo.IsEmpty())
            return;
        GlStateManager.EnableLighting();
        GlStateManager.EnableDepthTest();
        self.RenderGuiItem(ammo, x, y + Drop, Size, alpha);
        GlStateManager.DisableBlend();
    }
}
