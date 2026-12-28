using System;
using Arc.Api.Networking;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics.Files;

internal sealed class SchematicSending
{
    private readonly ServerPlayer _player;
    private readonly SchematicKey _key;
    private readonly byte[] _file;
    private int _sent;

    internal SchematicSending(ServerPlayer player, SchematicKey key, byte[] file)
    {
        _player = player;
        _key = key;
        _file = file;
    }

    internal static PacketByteBuf WriteKey(SchematicKey key)
    {
        return PacketByteBufs.Create().WriteString(key.Owner).WriteString(key.File).WriteInt(key.Stamp);
    }

    internal static SchematicKey ReadKey(PacketByteBuf buffer)
    {
        return new SchematicKey(buffer.ReadString(), buffer.ReadString(), buffer.ReadInt());
    }

    internal bool IsFor(ServerPlayer player, SchematicKey key) => player == _player && key == _key;

    internal bool Advance(int most)
    {
        if (_player.Removed || _player.Connection == null)
            return true;
        var piece = new byte[Math.Min(most, _file.Length - _sent)];
        Array.Copy(_file, _sent, piece, 0, piece.Length);
        ServerPlayNetworking.Send(_player, SchematicPackets.Piece,
            WriteKey(_key).WriteVarInt(_file.Length).WriteVarInt(_sent).WriteByteArray(piece));
        _sent += piece.Length;
        return _sent == _file.Length;
    }
}
