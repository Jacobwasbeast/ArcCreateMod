using System.Globalization;
using ArcCreate.Notices;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ArcCreate.Wrenches;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Sounds;

namespace ArcCreate.Stock.Gauges;

internal static class GaugeUse
{
    private const string BendKey = "arccreate.gauge.bend_";
    private const string InvalidKey = "create.logistics.filter.invalid_item";
    private const float SetVolume = 0.25f;
    private const float SetPitch = 0.1f;

    internal static void Click(GaugePanel panel, Player player, ItemInstance held)
    {
        bool isWrench = held.GetItem() is WrenchItem;
        if (!StockNetworks.MayUse(panel.Network, player))
            PlayerNotice.Tell(player, LinkedItem.ProtectedKey);
        else if (isWrench && GaugeConnections.CycleBends(panel, out int bend))
            PlayerNotice.Tell(player, BendKey + bend.ToString(CultureInfo.InvariantCulture));
        else if (panel.Item.IsEmpty() && !held.IsEmpty() && !isWrench)
            SetItem(panel, player, held);
        else
            GaugePackets.Open(player, panel);
    }

    internal static void SetItem(GaugePanel panel, Player player, ItemInstance item)
    {
        if (panel.SetItem(item))
        {
            StockSounds.Play(panel.Level, panel.Gauge.Pos, SoundEvents.ItemframeAddItem, SetVolume, SetPitch);
            return;
        }

        StockSounds.Deny(panel.Level, panel.Gauge.Pos);
        PlayerNotice.Tell(player, InvalidKey);
    }
}
