using Arc.Api.Client.Rendering;
using Arc.Api.Util;
using ArcCreate.Equipment.Toolboxes;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Equipment;

internal static class ToolbeltMarkers
{
    private const int SlotWidth = 20;
    private const int Left = 1;
    private const int Lift = 1;

    private static readonly GuiRegion s_away = new(0, 130, 20, 24);
    private static readonly GuiRegion s_near = new(20, 130, 20, 24);
    private static readonly GuiRegion s_selectedAway = new(0, 155, 22, 22);
    private static readonly GuiRegion s_selectedNear = new(22, 155, 22, 22);

    internal static void Register()
    {
        HudLayerRegistry.AttachAfter(VanillaHudLayers.Hotbar, new Identifier(CreateMod.Id, "toolbelt"), Draw);
    }

    private static void Draw(HudDrawContext context, float tickDelta)
    {
        LocalPlayer player = Minecraft.GetInstance().LocalPlayers[context.PlayerId];
        if (player == null || player.IsSpectator() || Toolbelts.Of(player) is not { } belt)
            return;
        for (int slot = 0; slot < Toolbelt.Slots; slot++)
        {
            if (belt[slot] is not { } link)
                continue;
            bool isNear = Toolbelts.IsNear(player, link.Pos);
            int offset = player.Inventory.Selected == slot ? 1 : 0;
            GuiRegion region = offset > 0 ? isNear ? s_selectedNear : s_selectedAway : isNear ? s_near : s_away;
            GuiSheet.Widgets.Draw(context.GetPainter(), region, context.HotbarLeft + Left + slot * SlotWidth - offset,
                context.HotbarTop - Lift + offset, 1.0f, context.Opacity);
        }
    }
}
