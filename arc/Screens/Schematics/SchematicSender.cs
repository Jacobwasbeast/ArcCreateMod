using System;
using Arc.Api.Client.Event.Lifecycle;
using Arc.Api.Client.Networking;
using Arc.Api.Networking;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Table;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;

namespace ArcCreate.Screens.Schematics;

internal sealed class SchematicSender
{
    private static readonly SchematicSender[] s_all = { new(), new(), new(), new() };

    private byte[] _file;
    private int _sent;

    internal static void Register()
    {
        ClientPlayConnectionEvents.Disconnect.Register((handler, client) =>
        {
            foreach (SchematicSender sender in s_all)
                sender._file = null;
        });
        ClientTickEvents.EndClientTick.Register(game =>
        {
            for (int pad = 0; pad < s_all.Length; pad++)
                if (game.LocalPlayers[pad] is LocalPlayer player)
                    s_all[pad].Tick(player);
        });
    }

    internal static void Send(int pad, string name) => s_all[pad].Start(pad, name);

    private void Start(int pad, string name)
    {
        byte[] file = SchematicFolder.Local.Read(name);
        if (file == null || file.Length == 0)
            PadMessages.Show(pad, "arccreate.schematic.broken_file");
        else if (file.Length > SchematicLimits.LargestFile)
            PadMessages.Show(pad, "arccreate.schematic.file_too_large");
        else
        {
            ClientPlayNetworking.Send(Minecraft.GetInstance().LocalPlayers[pad].PacketListener,
                SchematicUploads.Begin, PacketByteBufs.Create().WriteString(name).WriteVarInt(file.Length));
            _file = file;
            _sent = 0;
        }
    }

    private void Tick(LocalPlayer player)
    {
        if (_file == null)
            return;
        var piece = new byte[Math.Min(SchematicLimits.LargestPiece, _file.Length - _sent)];
        Array.Copy(_file, _sent, piece, 0, piece.Length);
        ClientPlayNetworking.Send(player.PacketListener, SchematicUploads.Piece,
            PacketByteBufs.Create().WriteByteArray(piece));
        _sent += piece.Length;
        if (_sent == _file.Length)
            _file = null;
    }
}
