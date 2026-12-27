using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Schematics.Files;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics.Table;

internal static class SchematicUploads
{
    internal const string BrokenKey = "arccreate.schematic.broken_file";
    private const string TooLargeKey = "arccreate.schematic.file_too_large";

    private static readonly List<SchematicUpload> s_uploads = new();

    internal static Identifier Begin { get; } = new(CreateMod.Id, "schematic_upload");
    internal static Identifier Piece { get; } = new(CreateMod.Id, "schematic_upload_piece");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Begin, (server, player, handler, buffer, sender) =>
            Start(player, buffer.ReadString(SchematicLimits.LongestName), buffer.ReadVarInt()));
        ServerPlayNetworking.RegisterGlobalReceiver(Piece, (server, player, handler, buffer, sender) =>
        {
            byte[] piece = buffer.ReadByteArray(SchematicLimits.LargestPiece);
            foreach (SchematicUpload upload in s_uploads)
                if (upload.Player == player)
                    upload.Add(piece);
        });
    }

    internal static void Clear() => s_uploads.Clear();

    internal static void Tick()
    {
        for (int i = s_uploads.Count - 1; i >= 0; i--)
            if (s_uploads[i].Advance())
                s_uploads.RemoveAt(i);
    }

    private static void Start(ServerPlayer player, string file, int size)
    {
        if (player.ContainerMenu is not SchematicTableMenu { Table: { CanStart: true } table } ||
            !SchematicNames.IsSafe(file))
            return;
        foreach (SchematicUpload upload in s_uploads)
            if (upload.Player == player)
                return;
        if (size <= 0 || size > SchematicLimits.LargestFile)
        {
            table.Refuse(size > 0 ? TooLargeKey : BrokenKey);
            return;
        }

        table.Start(file);
        s_uploads.Add(new SchematicUpload(player, table, file, size));
    }
}
