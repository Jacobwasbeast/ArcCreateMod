using System;
using System.Collections.Generic;
using Arc.Api.Client.Hints;
using Arc.Api.Client.Item;
using Arc.Api.Client.Models;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Worldshaping;
using ArcCreate.Kinetics;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Equipment;

internal static class WorldshaperRenderer
{
    private const float TicksPerSecond = 20.0f;
    private const float TurnsPerSecond = -25.0f;
    private const float PulsePace = 5.0f;
    private const float KickShare = 5.0f;
    private const float WheelHeight = -0.155f;
    private const float IconX = -0.3f;
    private const float IconY = -0.45f;
    private const float IconScale = 0.25f;

    private static readonly Identifier s_body = new(CreateMod.Id, "item/handheld_worldshaper/item");
    private static readonly Identifier s_core = new(CreateMod.Id, "item/handheld_worldshaper/core");
    private static readonly Identifier s_coreGlow = new(CreateMod.Id, "item/handheld_worldshaper/core_glow");
    private static readonly Identifier s_wheel = new(CreateMod.Id, "item/handheld_worldshaper/accelerator");
    private static readonly Dictionary<string, ItemInstance> s_icons = new();

    private static ItemTransforms s_transforms;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(context =>
        {
            context.AddModel(s_body);
            context.AddModel(s_core);
            context.AddModel(s_coreGlow);
            context.AddModel(s_wheel);
            s_transforms = ModelTransforms.Read(context, s_body);
        });
        BuiltinItemRendererRegistry.Register(WorldshaperItem.Shaper, Render);
        GadgetHands.Add(WorldshaperItem.Shaper, new WorldshaperPose());
        ItemTooltipCallback.Event.Register(Describe);
        ButtonPromptCallback.Event.Register(ShowPrompt);
    }

    internal static ItemInstance GetIcon(ItemInstance shaper)
    {
        if (!ShaperMaterial.IsSet(shaper))
            return ItemInstance.Empty;
        string name = ShaperMaterial.GetName(shaper);
        if (!s_icons.TryGetValue(name, out ItemInstance icon))
        {
            icon = new ItemInstance(ShaperMaterial.Of(shaper).State.GetBlock());
            s_icons.Add(name, icon);
        }

        return icon;
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        float partialTicks = Minecraft.GetInstance().Timer.RenderPartialTicks;
        double time = RotationClock.GetTime(partialTicks) / TicksPerSecond;
        InteractionHand? hand = FindHand(Minecraft.GetInstance().Player, stack);
        float kick = hand is { } held
            ? Math.Clamp(GadgetRecoil.Of(Minecraft.GetInstance().Player.UserIndex, held).Get(partialTicks) * KickShare,
                0.0f, 1.0f)
            : 0.0f;
        float light = hand == null ? Math.Clamp((float)Math.Sin(time * PulsePace), 0.0f, 1.0f) : kick;
        ItemPainter painter = ItemPainter.Start(renderer, stack, alpha, s_transforms.GetTransform(view), leftHand);
        if (view == TransformType.GUI)
            DrawIcon(renderer, GetIcon(stack), alpha);
        painter.Draw(s_body);
        painter.DrawGlowing(s_core, holder, light);
        painter.DrawGlowing(s_coreGlow, holder, light);
        GlStateManager.Translatef(0.0f, WheelHeight, 0.0f);
        double turn = time * TurnsPerSecond + kick * RotationClock.FullTurn;
        GlStateManager.Rotatef((float)(turn % RotationClock.FullTurn), 0.0f, 0.0f, 1.0f);
        GlStateManager.Translatef(0.0f, -WheelHeight, 0.0f);
        painter.Draw(s_wheel);
    }

    private static void DrawIcon(ItemRenderer renderer, ItemInstance icon, float alpha)
    {
        if (icon.IsEmpty())
            return;
        GlStateManager.PushMatrix();
        GlStateManager.Translatef(IconX, IconY, 0.0f);
        GlStateManager.Scalef(IconScale, IconScale, IconScale);
        renderer.RenderStatic(icon, null, TransformType.None, alpha, false, null);
        GlStateManager.PopMatrix();
    }

    private static InteractionHand? FindHand(LocalPlayer player, ItemInstance stack)
    {
        if (player == null || player.GetMainHandItem() == stack)
            return player == null ? null : InteractionHand.MainHand;
        return player.GetOffhandItem() == stack ? InteractionHand.OffHand : null;
    }

    private static void Describe(ItemInstance stack, TooltipContext context, List<HtmlString> lines)
    {
        if (stack.GetItem() != WorldshaperItem.Shaper || GetIcon(stack) is not { } icon || icon.IsEmpty())
            return;
        string text = L10N.GetString("create.terrainzapper.usingBlock")
            .Replace("%1$s", icon.GetHoverName(), StringComparison.Ordinal);
        lines.Add(new HtmlString("", MinecraftColour.HTMLColor7, false, false, 0) { Text = text });
    }

    private static void ShowPrompt(ButtonPrompts prompts)
    {
        Player player = prompts.GetPlayer();
        if (WorldshaperItem.FindActive(player) is not { } shaper)
            return;
        prompts.ClearAttack();
        if (player.IsSneaking())
        {
            prompts.SetUse("tooltip.arccreate.configure");
            return;
        }

        if (ShaperSettings.Of(shaper) is { } settings)
            prompts.SetUse(settings.Tool.NameKey);
        else
            prompts.ClearUse();
        if (shaper == player.GetMainHandItem() && prompts.GetTargetBlock() != null)
            prompts.SetAttack("tooltip.arccreate.pick_material");
    }
}
