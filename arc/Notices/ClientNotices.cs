using Arc.Api.Client.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;

namespace ArcCreate.Notices;

internal static class ClientNotices
{
    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(PlayerNotice.Channel,
            (client, handler, buffer, sender) => Show(client, handler, buffer.ReadString()));
    }

    private static void Show(Minecraft client, ClientPacketListener handler, string key)
    {
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                player.DisplayClientMessage(key, true);
    }
}
