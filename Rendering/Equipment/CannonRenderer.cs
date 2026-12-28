using System;
using System.Collections.Generic;
using System.Globalization;
using Arc.Api.Client.Item;
using Arc.Api.Client.Models;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Cannons;
using ArcCreate.Kinetics;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Items;
using ConsolesForever.Client.Renderer.State;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Rendering.Equipment;

internal static class CannonRenderer
{
    private const string LangKey = "create.potato_cannon.ammo.";
    private const float CogPace = -2.5f;
    private const float CogHeight = 0.5f / 16.0f;
    private const float KickTurns = 5.0f;

    private static readonly Identifier s_body = new(CreateMod.Id, "item/potato_cannon/item");
    private static readonly Identifier s_cog = new(CreateMod.Id, "item/potato_cannon/cog");

    private static ItemTransforms s_transforms;

    internal static void Register()
    {
        ModelLoadingRegistry.Register(context =>
        {
            context.AddModel(s_body);
            context.AddModel(s_cog);
            s_transforms = ModelTransforms.Read(context, s_body);
        });
        BuiltinItemRendererRegistry.Register(CreateCannons.Cannon, Render);
        GadgetHands.Add(CreateCannons.Cannon, new CannonPose());
        ClientPlayNetworking.RegisterGlobalReceiver(CannonEffects.Shot,
            (client, handler, buffer, sender) => CannonEffects.ShowShot(handler.Level, buffer));
        ItemTooltipCallback.Event.Register(Describe);
    }

    private static void Render(ItemRenderer renderer, ItemInstance stack, LivingEntity holder, TransformType view,
        float alpha, bool leftHand)
    {
        float partialTicks = Minecraft.GetInstance().Timer.RenderPartialTicks;
        float turn = (float)(RotationClock.GetTime(partialTicks) * CogPace % RotationClock.FullTurn);
        if (holder is LocalPlayer player && FindHand(player, stack) is { } hand)
            turn += RotationClock.FullTurn *
                    Math.Clamp(GadgetRecoil.Of(player.UserIndex, hand).Get(partialTicks) * KickTurns, 0.0f, 1.0f);
        ItemPainter painter = ItemPainter.Start(renderer, stack, alpha, s_transforms.GetTransform(view), leftHand);
        painter.Draw(s_body);
        GlStateManager.Translatef(0.0f, CogHeight, 0.0f);
        GlStateManager.Rotatef(turn, 0.0f, 0.0f, 1.0f);
        GlStateManager.Translatef(0.0f, -CogHeight, 0.0f);
        painter.Draw(s_cog);
    }

    private static InteractionHand? FindHand(LocalPlayer player, ItemInstance stack)
    {
        if (player.GetMainHandItem() == stack)
            return InteractionHand.MainHand;
        return player.GetOffhandItem() == stack ? InteractionHand.OffHand : null;
    }

    private static void Describe(ItemInstance stack, TooltipContext context, List<HtmlString> lines)
    {
        if (stack.GetItem() != CreateCannons.Cannon || Minecraft.GetInstance().Player is not { } player)
            return;
        ItemInstance ammo = PotatoCannonItem.FindAmmo(player);
        if (ProjectileTypes.Find(ammo) is not { } type)
            return;
        float factor = PotatoCannonItem.GetDamageFactor(stack);
        float extra = PotatoCannonItem.GetExtraKnockback(stack);
        AddLine(lines, "", MinecraftColour.Notset);
        AddLine(lines, ammo.GetHoverName() + ":", MinecraftColour.HTMLColor7);
        AddLine(lines, Fill("attack_damage", type.Damage * factor), Shade(factor > 1.0f));
        AddLine(lines, Fill("reload_ticks", type.ReloadTicks), Shade(false));
        AddLine(lines, Fill("knockback", type.Knockback + extra), Shade(extra > 0.0f));
    }

    private static MinecraftColour Shade(bool isRaised)
    {
        return isRaised ? MinecraftColour.HTMLColorA : MinecraftColour.HTMLColor2;
    }

    private static string Fill(string key, float value)
    {
        return " " + L10N.GetString(LangKey + key)
            .Replace("%1$s", value.ToString("0.##", CultureInfo.InvariantCulture));
    }

    private static void AddLine(List<HtmlString> lines, string text, MinecraftColour colour)
    {
        lines.Add(new HtmlString("", colour, false, false, 0) { Text = text });
    }
}
