using System;
using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Goggles;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Components;
using ConsolesForever.Client.Gui.Components.Touch;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;

namespace ArcCreate.Rendering.Equipment;

internal static class GoggleReadout
{
    private const int CentreGap = 20;
    private const int IconWidth = 18;
    private const int IconLeft = 4;
    private const int IconTop = 1;
    private const int Padding = 5;
    private const int Rise = 16;
    private const int ScreenEdge = 4;
    private const float FadeTicks = 8.0f;
    private const float SlideDistance = 8.0f;

    private static readonly GoggleView[] s_views = { new(), new(), new(), new() };
    private static ItemInstance s_icon;

    internal static void Register()
    {
        s_icon = new ItemInstance(GogglesItem.Goggles);
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, new Identifier(CreateMod.Id, "goggle_info"), Draw);
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || player.IsSpectator() || context.PlayerId >= s_views.Length)
            return;
        GoggleView view = s_views[context.PlayerId];
        if (view.Find(player, PlayerAims.Find(context.PlayerId), context) is not { } layout)
            return;
        float fade = Math.Clamp(view.GetAge(player, tickDelta) / FadeTicks, 0.0f, 1.0f);
        int width = layout.Width + IconWidth + Padding * 2;
        int height = layout.Height + Padding * 2;
        int left = Math.Max(ScreenEdge, Math.Min(context.ScaledWidth / 2 + CentreGap,
            context.ScaledWidth - width - ScreenEdge));
        int top = Math.Max(ScreenEdge, Math.Min(context.ScaledHeight / 2 - Rise, FindBottom(context) - height));
        left += (int)(MathF.Pow(1.0f - fade, 3.0f) * SlideDistance);
        MenuPainter painter = context.GetPainter();
        float alpha = fade * context.Opacity;
        MenuLegacyArt.DescriptionPanel(painter, left, top, left + width, top + height, alpha);
        layout.Draw(painter, left + Padding + IconWidth, top + Padding, alpha);
        context.DrawItem(s_icon, left + IconLeft, top + IconTop);
    }

    private static int FindBottom(HudDrawContext context)
    {
        if (!TouchControls.ActionsTop(context.PlayerId, out float actions))
            return context.StatusTop;
        MenuFrame frame = context.GetPainter().Frame;
        return Math.Min(context.StatusTop, (int)((actions - frame.OriginY) / frame.Unit));
    }
}
