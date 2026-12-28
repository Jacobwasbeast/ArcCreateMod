using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;

namespace ArcCreate.Rendering.Equipment;

internal static class PlayerArm
{
    internal static void TurnToGrip(float side)
    {
        GlStateManager.Translatef(-side, 3.6f, 3.5f);
        GlStateManager.Rotatef(side * 120.0f, 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(200.0f, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(side * -135.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(side * 5.6f, 0.0f, 0.0f);
        GlStateManager.Rotatef(side * 40.0f, 0.0f, 1.0f, 0.0f);
    }

    internal static void Draw(ItemInHandRenderer hands, LocalPlayer player, bool isRight)
    {
        Minecraft game = hands.Minecraft;
        GlStateManager.BindTexture(game.Textures.LoadMemTexture(player.SkinLocation, player.GetTexture()));
        game.Textures.ClearLastBoundId();
        GlStateManager.DisableCull();
        var renderer = (PlayerRenderer)hands.EntityRenderDispatcher.GetRenderer(player);
        if (isRight)
            renderer.RenderRightHand(player);
        else
            renderer.RenderLeftHand(player);
        GlStateManager.EnableCull();
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
    }
}
