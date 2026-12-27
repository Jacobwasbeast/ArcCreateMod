using System;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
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
            (client, handler, buffer, sender) => Show(client, handler, buffer.ReadString(), buffer.ReadItemStack(),
                ReadArguments(buffer)));
    }

    private static string[] ReadArguments(PacketByteBuf buffer)
    {
        string[] arguments = new string[buffer.ReadByte()];
        for (int i = 0; i < arguments.Length; i++)
            arguments[i] = buffer.ReadString();
        return arguments;
    }

    private static void Show(Minecraft client, ClientPacketListener handler, string key, ItemInstance subject,
        string[] arguments)
    {
        string message = subject.IsEmpty()
            ? arguments.Length == 0 ? key : Phrase.Of(key, arguments)
            : L10N.GetString(key).Replace("%1$s", subject.GetHoverName(), StringComparison.Ordinal);
        foreach (MultiplayerLocalPlayer player in client.LocalPlayers)
            if (player != null && player.PacketListener == handler)
                player.DisplayClientMessage(message, true);
    }
}
