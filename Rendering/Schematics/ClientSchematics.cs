using System.Collections.Generic;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Schematics;
using ArcCreate.Schematics.Files;
using ConsolesForever.Client.Players;

namespace ArcCreate.Rendering.Schematics;

internal static class ClientSchematics
{
    private const int MostKept = 8;

    private static readonly Dictionary<SchematicKey, SchematicDownload> s_downloads = new();
    private static readonly List<SchematicKey> s_order = new();

    internal static void Register()
    {
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            s_downloads.Clear();
            s_order.Clear();
        });
        ClientPlayNetworking.RegisterGlobalReceiver(SchematicPackets.Piece, (client, handler, buffer, sender) =>
        {
            SchematicKey key = SchematicSending.ReadKey(buffer);
            int size = buffer.ReadVarInt();
            int start = buffer.ReadVarInt();
            if (s_downloads.TryGetValue(key, out SchematicDownload download))
                download.Add(size, start, buffer.ReadByteArray());
        });
    }

    internal static SchematicDownload Find(LocalPlayer player, SchematicKey key)
    {
        if (s_downloads.TryGetValue(key, out SchematicDownload download))
            return download;
        while (s_order.Count >= MostKept)
        {
            s_downloads.Remove(s_order[0]);
            s_order.RemoveAt(0);
        }

        download = new SchematicDownload();
        s_downloads.Add(key, download);
        s_order.Add(key);
        ClientPlayNetworking.Send(player.PacketListener, SchematicPackets.Request, PacketByteBufs.Create());
        return download;
    }
}
