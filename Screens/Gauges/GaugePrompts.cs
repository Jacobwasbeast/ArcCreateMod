using Arc.Api.Client.Hints;
using ArcCreate.Stock.Gauges;
using ArcCreate.Stock.Links;
using ArcCreate.Wrenches;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.Screens.Gauges;

internal static class GaugePrompts
{
    private const string Prefix = "tooltip.arccreate.";

    internal static void Register() => ButtonPromptCallback.Event.Register(Show);

    private static void Show(ButtonPrompts prompts)
    {
        if (prompts.GetTargetBlock() is not { } state || prompts.GetPlayer() is not LocalPlayer
            {
                UserIndex: >= 0
            } player)
            return;
        GaugeWiring wiring = GaugeWiring.Of(player.UserIndex);
        if (wiring.IsActive)
            prompts.SetUse(Prefix + (wiring.IsMoving ? "gauge_move" : "connect"));
        else if (!player.IsSneaking() && state.GetBlock() is FactoryGaugeBlock && FindAimed(player) is { } panel)
            prompts.SetUse(Prefix + Choose(panel, prompts.GetHeldItem()));
    }

    private static GaugePanel FindAimed(LocalPlayer player)
    {
        HitResult hit = Minecraft.GetInstance().HitResult;
        BlockPos pos = hit.AsBlockPos;
        return player.Level.GetBlockEntity(pos) is FactoryGaugeBlockEntity gauge
            ? gauge.GetPanel(gauge.FindSlot((float)(hit.Location.X - pos.X), (float)(hit.Location.Y - pos.Y),
                (float)(hit.Location.Z - pos.Z)))
            : null;
    }

    private static string Choose(GaugePanel panel, ItemInstance held)
    {
        if (held.GetItem() is WrenchItem)
            return panel.Targets.Count + panel.Links.Count > 0 ? "change" : "gauge_configure";
        if (panel.Item.IsEmpty())
            return held.IsEmpty() ? "gauge_monitor" : "gauge_set";
        return held.GetItem() is LinkedItem ? "stock_tune" : "gauge_configure";
    }
}
