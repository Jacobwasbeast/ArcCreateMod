using System;
using Arc.Api.Client.Networking;
using Arc.Api.Client.Screen;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Stock.Requesters;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Client;
using ConsolesForever.Client.Gui.Scenes;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;

namespace ArcCreate.Screens.Stock;

internal static class StockScreens
{
    private static ClientScreenType s_request;
    private static ClientScreenType s_categories;
    private static ClientScreenType s_requester;

    internal static int RequestId => s_request.SceneId;
    internal static int CategoriesId => s_categories.SceneId;
    internal static int RequesterId => s_requester.SceneId;

    internal static void Register()
    {
        s_request = ClientScreenType.Register(new Identifier(CreateMod.Id, "stock_keeper"),
            (pad, data, layer) => new RequestScene(pad, layer, (RequestOpening)data));
        s_categories = ClientScreenType.Register(new Identifier(CreateMod.Id, "stock_categories"),
            (pad, data, layer) => new CategoryScene(pad, layer, (BlockPos)data));
        s_requester = ClientScreenType.Register(new Identifier(CreateMod.Id, "requester"),
            (pad, data, layer) => new RequesterScene(pad, layer, (BlockPos)data));
        Listen(TickerPackets.Categories, (player, pos, buffer) => s_categories.Open(player.UserIndex, pos));
        Listen(RequesterPackets.Menu, (player, pos, buffer) => s_requester.Open(player.UserIndex, pos));
        Listen(TickerPackets.Request, (player, pos, buffer) => s_request.Open(player.UserIndex,
            new RequestOpening(pos, buffer.ReadBoolean(), buffer.ReadBoolean())));
        Listen(TickerPackets.Stock, (player, pos, buffer) => FindRequest(player)?.Receive(pos, buffer));
        Listen(TickerPackets.Dismiss, (player, pos, buffer) => FindRequest(player)?.Dismiss(pos));
    }

    private static RequestScene FindRequest(LocalPlayer player)
    {
        return ConsoleUIController.Instance.GetTopScene(player.UserIndex, UILayerId.Scene, UIGroupId.PlayerDefault) as
            RequestScene;
    }

    internal static void Listen(Identifier channel, Action<LocalPlayer, BlockPos, PacketByteBuf> handle)
    {
        Listen(channel, (player, buffer) => handle(player, buffer.ReadBlockPos(), buffer));
    }

    internal static void Listen(Identifier channel, Action<LocalPlayer, PacketByteBuf> handle)
    {
        ClientPlayNetworking.RegisterGlobalReceiver(channel, (client, handler, buffer, sender) =>
        {
            if (FindPlayer(client, handler) is { UserIndex: >= 0 } player)
                handle(player, buffer);
        });
    }

    private static LocalPlayer FindPlayer(Minecraft client, ClientPacketListener handler)
    {
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                return player;
        return null;
    }
}
