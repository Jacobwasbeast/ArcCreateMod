using ArcCreate.Equipment.Grips;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Entities.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class GripHands
{
    private const float EquipDrop = -0.6f;
    private const float EquipShare = 0.25f;
    private const float StretchDistance = 2.25f;
    private const float BlockSize = 1.25f;

    internal static bool Draw(ItemInHandRenderer hands, LocalPlayer player, float partialTicks, InteractionHand hand,
        float swing, ItemInstance held, float equip)
    {
        ItemInstance offhand = hands.OffHandItem;
        bool inOffhand = ExtendoGripItem.IsGrip(offhand);
        if (!inOffhand && !ExtendoGripItem.IsGrip(held))
            return false;
        if (hand != InteractionHand.MainHand)
            return true;
        bool isRight = player.GetMainArm() == HumanoidArm.Right;
        float side = isRight ? 1.0f : -1.0f;
        bool holdsBlock = held.GetItem() is BlockItem;
        GripSwing stretching = GripSwing.Of(player);
        stretching.Follow(swing);
        float stretch = stretching.Get(partialTicks);
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(side * 0.54f, -0.4f + (holdsBlock ? 0.0f : equip * EquipShare) * EquipDrop, -0.42f);
        DrawArm(hands, player, side, isRight);
        GlStateManager.Color4f(1.0f, 1.0f, 1.0f, 1.0f);
        GlStateManager.Translatef(side * -0.1f, 0.0f, -0.3f);
        TransformType view = isRight ? TransformType.FirstPersonRightHand : TransformType.FirstPersonLeftHand;
        hands.RenderItem(player, inOffhand ? offhand : held, view, !isRight, 0, true);
        if (inOffhand)
            DrawHeld(hands, player, held, view, side, stretch);
        GlStateManager.PopMatrix();
        return true;
    }

    private static void DrawArm(ItemInHandRenderer hands, LocalPlayer player, float side, bool isRight)
    {
        Minecraft game = hands.Minecraft;
        GlStateManager.PushMatrix();
        GlStateManager.Rotatef(side * 75.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(-side, 3.6f, 3.5f);
        GlStateManager.Rotatef(side * 120.0f, 0.0f, 0.0f, 1.0f);
        GlStateManager.Rotatef(200.0f, 1.0f, 0.0f, 0.0f);
        GlStateManager.Rotatef(side * -135.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(side * 5.6f, 0.0f, 0.0f);
        GlStateManager.Rotatef(side * 40.0f, 0.0f, 1.0f, 0.0f);
        GlStateManager.Translatef(side * 0.05f, -0.3f, -0.3f);
        GlStateManager.BindTexture(game.Textures.LoadMemTexture(player.SkinLocation, player.GetTexture()));
        game.Textures.ClearLastBoundId();
        GlStateManager.DisableCull();
        var renderer = (PlayerRenderer)hands.EntityRenderDispatcher.GetRenderer(player);
        if (isRight)
            renderer.RenderRightHand(player);
        else
            renderer.RenderLeftHand(player);
        GlStateManager.EnableCull();
        GlStateManager.PopMatrix();
    }

    private static void DrawHeld(ItemInHandRenderer hands, LocalPlayer player, ItemInstance held, TransformType view,
        float side, float stretch)
    {
        GripRenderer.ApplyTransform(view, side < 0.0f);
        GlStateManager.Translatef(side * -0.05f, 0.15f, -1.2f - stretch * StretchDistance);
        if (GripRenderer.HoldsSolidBlock(held))
        {
            GlStateManager.Rotatef(side * 45.0f, 0.0f, 1.0f, 0.0f);
            GlStateManager.Translatef(side * 0.15f, -0.15f, -0.05f);
            GlStateManager.Scalef(BlockSize, BlockSize, BlockSize);
        }

        hands.RenderItem(player, held, view, side < 0.0f, 0, true);
    }
}
