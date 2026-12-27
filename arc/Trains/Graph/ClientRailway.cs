using Arc.Api.Client.Networking;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Platform;

namespace ArcCreate.Trains.Graph;

internal static class ClientRailway
{
    internal static void Register()
    {
        ClientPlayNetworking.RegisterGlobalReceiver(RailwayFeed.Channel, (client, handler, buffer, sender) =>
        {
            if (IsMain(client, handler))
                RailwayReader.Read(buffer);
        });
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            if (IsMain(client, handler))
                Railway.Client = new Railway();
        });
    }

    internal static bool IsMain(Minecraft client, object handler)
    {
        MultiplayerLocalPlayer player = client.LocalPlayers[C4JProfile.Instance.GetPrimaryPad()];
        return player == null || player.PacketListener == handler;
    }
}
