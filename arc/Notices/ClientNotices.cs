using System;
using Arc.Api.Client.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Network;
using ConsolesForever.Client.Players;
using ConsolesForever.Items;
using ConsolesForever.Util.Text;

namespace ArcCreate.Notices;

internal static class ClientNotices
{
    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(PlayerNotice.Channel,
            (client, handler, buffer, sender) => Show(client, handler, buffer.ReadString(), buffer.ReadItemStack()));
    }

    private static void Show(Minecraft client, ClientPacketListener handler, string key, ItemInstance subject)
    {
        string message = subject.IsEmpty()
            ? key
            : L10N.GetString(key).Replace("%1$s", subject.GetHoverName(), StringComparison.Ordinal);
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                player.DisplayClientMessage(message, true);
    }
}
