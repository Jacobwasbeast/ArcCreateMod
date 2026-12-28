using System;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Sandpaper;
using ConsolesForever.Client;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Entities;
using ConsolesForever.Items;

namespace ArcCreate.Rendering;

internal sealed class PolishedItem
{
    private const float GuiLift = 0.2f;
    private const float GuiScale = 0.75f;
    private const float HandAngle = 40.0f;
    private const float BobShare = 0.8f;
    private const float BobReach = 0.1f;
    private const float BobSpeed = MathF.PI / 4.0f;

    private readonly ItemInstance _paper;

    private PolishedItem(Item item)
    {
        _paper = new ItemInstance(item);
    }

    internal static void Register(Item item)
    {
        ItemModelRegistry.RegisterPredicate(item, new Identifier(CreateMod.Id, "polishing"),
            (stack, level, holder) => SandpaperItem.IsPolishing(stack) ? 1.0f : 0.0f);
        BuiltinItemRendererRegistry.Register(item, new PolishedItem(item).Render);
    }

    private void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view, float alpha,
        bool leftHand)
    {
        GlStateManager.PopMatrix();
        GlStateManager.PopMatrix();
        GlStateManager.PushMatrix();
        ItemTransforms.Apply(ItemTransforms.GetTransforms(_paper, holder).GetTransform(view), leftHand);
        GlStateManager.PushMatrix();
        float side = leftHand ? -1.0f : 1.0f;
        int remaining = holder?.UseItemRemaining ?? 0;
        GlStateManager.PushMatrix();
        float time = remaining - Minecraft.GetInstance().Timer.RenderPartialTicks + 1.0f;
        PlacePolished(view == TransformType.GUI, side, time, stack.GetUseDuration());
        renderer.RenderStatic(SandpaperItem.GetPolished(stack), holder, TransformType.None, alpha, false, null);
        GlStateManager.PopMatrix();
        if (remaining > 0 && view is TransformType.FirstPersonLeftHand or TransformType.FirstPersonRightHand)
        {
            GlStateManager.Translatef(side * 0.5f, 0.0f, -0.25f);
            GlStateManager.Rotatef(side * 40.0f, 0.0f, 0.0f, 1.0f);
            GlStateManager.Rotatef(side * 10.0f, 1.0f, 0.0f, 0.0f);
            GlStateManager.Rotatef(side * 90.0f, 0.0f, 1.0f, 0.0f);
        }

        renderer.RenderStatic(_paper, holder, TransformType.None, alpha, false, null);
    }

    private static void PlacePolished(bool isFlat, float side, float time, int duration)
    {
        if (isFlat)
        {
            GlStateManager.Translatef(0.0f, GuiLift, 1.0f);
            GlStateManager.Scalef(GuiScale, GuiScale, GuiScale);
        }
        else
        {
            GlStateManager.Rotatef(side * HandAngle, 0.0f, 1.0f, 0.0f);
        }

        if (time / duration >= BobShare)
            return;
        float bob = -Math.Abs(MathF.Cos(time * BobSpeed) * BobReach);
        GlStateManager.Translatef(isFlat ? bob : 0.0f, bob, 0.0f);
    }
}
