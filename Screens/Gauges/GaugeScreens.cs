using Arc.Api.Client.Screen;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Screens.Stock;
using ArcCreate.Stock.Gauges;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Screens.Gauges;

internal static class GaugeScreens
{
    private static ClientScreenType s_settings;
    private static ClientScreenType s_item;

    internal static int SettingsId => s_settings.SceneId;
    internal static int ItemId => s_item.SceneId;

    internal static void Register()
    {
        s_settings = ClientScreenType.Register(new Identifier(CreateMod.Id, "gauge_settings"),
            (pad, data, layer) => new GaugeScene(pad, layer, (GaugePanel)data));
        s_item = ClientScreenType.Register(new Identifier(CreateMod.Id, "gauge_item"),
            (pad, data, layer) => new GaugeItemScene(pad, layer, (GaugePanel)data));
        StockScreens.Listen(GaugePackets.Menu, Open);
        StockScreens.Listen(GaugePackets.Answers, Answer);
        GaugeWiring.Register();
        GaugePrompts.Register();
    }

    private static void Open(LocalPlayer player, BlockPos pos, PacketByteBuf buffer)
    {
        if (GaugePanel.Find(player.Level, new GaugePlace(pos, buffer.ReadVarInt())) is { } panel)
            (panel.Item.IsEmpty() ? s_item : s_settings).Open(player.UserIndex, panel);
    }

    private static void Answer(LocalPlayer player, BlockPos pos, PacketByteBuf buffer)
    {
        if (GaugePanel.Find(player.Level, new GaugePlace(pos, buffer.ReadVarInt())) is not { } panel)
            return;
        panel.Bulb.Flash();
        for (int count = buffer.ReadVarInt(); count > 0; count--)
        {
            GaugePlace from = GaugePlace.Read(buffer);
            bool isSent = buffer.ReadBoolean();
            if (GaugeWire.Find(panel.Inputs, from) is { } wire)
                wire.IsFailing = !isSent;
        }
    }
}
