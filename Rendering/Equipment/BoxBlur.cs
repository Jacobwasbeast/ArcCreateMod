using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Cardboard;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Client.Renderer.Textures;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rendering.Equipment;

internal static class BoxBlur
{
    private const int Players = 4;
    private const float Speed = 0.25f;
    private const float Snap = 1.0f / 128.0f;
    private const float Opaque = 255.0f;
    private const int AlphaShift = 24;
    private const uint White = 0xFFFFFF;

    private static readonly ResourceLocation s_texture = new(CreateMod.Id, "misc/package_blur");
    private static readonly float[] s_now = new float[Players];
    private static readonly float[] s_before = new float[Players];

    internal static void Register()
    {
        ClientTickEvents.EndClientTick.Register(Tick);
        HudLayerRegistry.AttachBefore(VanillaHudLayers.Crosshair, new Identifier(CreateMod.Id, "box_blur"), Draw);
    }

    private static void Tick(Minecraft game)
    {
        for (int i = 0; i < Players; i++)
        {
            float target = CardboardDisguise.IsHiding(game.LocalPlayers[i]) ? 1.0f : 0.0f;
            s_before[i] = s_now[i];
            s_now[i] = MathF.Abs(target - s_now[i]) < Snap ? target : s_now[i] + (target - s_now[i]) * Speed;
        }
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || player.GetThirdPersonView(false) != 0 ||
            player.GetItemSlot(EquipmentSlot.Head).GetItem() is not CardboardArmorItem)
            return;
        float shown = Mth.Lerp(s_before[context.PlayerId], s_now[context.PlayerId], tickDelta);
        if (shown <= 0.0f)
            return;
        int texture = Minecraft.GetInstance().Textures.LoadTexture(TextureName.Unindexed, s_texture.ShortName);
        context.GetPainter().Image(texture, 0.0f, 0.0f, context.ScaledWidth, context.ScaledHeight, 0.0f, 0.0f, 1.0f,
            1.0f, (uint)(shown * Opaque) << AlphaShift | White);
    }
}
