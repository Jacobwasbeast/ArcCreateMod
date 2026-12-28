using System.Collections.Generic;
using Arc.Api.Networking;
using ConsolesForever.Nbt;

namespace ArcCreate.Contraptions.Networking;

internal static class ContraptionDownloads
{
    private static readonly Dictionary<int, byte[][]> s_downloads = new();

    internal static void Add(int entityId, int part, int parts, byte[] bytes)
    {
        if (part < 0 || part >= parts)
            return;
        if (!s_downloads.TryGetValue(entityId, out byte[][] received) || received.Length != parts || part == 0)
        {
            received = new byte[parts][];
            s_downloads[entityId] = received;
        }

        received[part] = bytes;
    }

    internal static void Finish(ContraptionEntity entity)
    {
        if (!s_downloads.TryGetValue(entity.Id, out byte[][] received))
            return;
        PacketByteBuf buf = PacketByteBufs.Create();
        foreach (byte[] part in received)
        {
            if (part == null)
                return;
            buf.WriteBytes(part);
        }

        s_downloads.Remove(entity.Id);
        CompoundTag tag = buf.ReadNbt();
        if (tag != null)
            entity.LoadMoved(tag);
    }

    internal static void Clear() => s_downloads.Clear();
}
