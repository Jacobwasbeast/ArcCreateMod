using System;
using System.Collections.Generic;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Networking;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Table;
using ArcCreate.Schematics.Templates;
using ArcCreate.Settings.Server;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics.Files;

internal static class ServerSchematics
{
    private const int KeptTicks = 5 * 60 * 20;
    private const int PieceSize = 16 * 1024;

    private static readonly Dictionary<SchematicKey, KeptSchematic> s_kept = new();
    private static readonly List<SchematicKey> s_expired = new();
    private static readonly List<SchematicSending> s_sendings = new();
    private static int s_tick;

    internal static void Register()
    {
        ServerTickEvents.EndServerTick.Register(server => Tick());
        ServerLifecycleEvents.ServerStopped.Register(server =>
        {
            s_kept.Clear();
            s_sendings.Clear();
            PrintJobs.Clear();
            CaptureJobs.Clear();
            SchematicUploads.Clear();
        });
    }

    internal static SchematicLoad Find(SchematicKey key)
    {
        if (!s_kept.TryGetValue(key, out KeptSchematic kept))
        {
            kept = new KeptSchematic(SchematicLoad.Start(() => SchematicFolder.UploadedBy(key.Owner).Read(key.File)));
            s_kept.Add(key, kept);
        }

        kept.LastUse = s_tick;
        return kept.Load;
    }

    internal static SchematicKey Keep(string owner, string file, byte[] content)
    {
        SchematicFolder.UploadedBy(owner).Keep(file, content, SchematicSettings.MostKept.Value);
        return SchematicKey.Of(owner, file, content);
    }

    internal static void Send(ServerPlayer player, SchematicKey key)
    {
        foreach (SchematicSending sending in s_sendings)
            if (sending.IsFor(player, key))
                return;
        if (SchematicFolder.UploadedBy(key.Owner).Read(key.File) is { } file &&
            file.Length <= SchematicLimits.LargestFile)
            s_sendings.Add(new SchematicSending(player, key, file));
        else
            ServerPlayNetworking.Send(player, SchematicPackets.Piece,
                SchematicSending.WriteKey(key).WriteVarInt(0).WriteVarInt(0).WriteByteArray(Array.Empty<byte>()));
    }

    private static void Tick()
    {
        s_tick++;
        for (int i = s_sendings.Count - 1; i >= 0; i--)
            if (s_sendings[i].Advance(PieceSize))
                s_sendings.RemoveAt(i);
        CaptureJobs.Tick();
        PrintJobs.Tick();
        SchematicUploads.Tick();
        if (s_tick % KeptTicks != 0)
            return;
        s_expired.Clear();
        foreach ((SchematicKey key, KeptSchematic kept) in s_kept)
            if (kept.LastUse < s_tick - KeptTicks)
                s_expired.Add(key);
        foreach (SchematicKey key in s_expired)
            s_kept.Remove(key);
    }
}
