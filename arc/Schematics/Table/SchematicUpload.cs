using System;
using ArcCreate.Notices;
using ArcCreate.Schematics.Blueprints;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Items;
using ConsolesForever.Server.Players;

namespace ArcCreate.Schematics.Table;

internal sealed class SchematicUpload
{
    private const int MostIdleTicks = 600;
    private const int SyncTicks = 5;
    private const string BrokenKey = "arccreate.schematic.broken_file";

    private readonly SchematicTableBlockEntity _table;
    private readonly string _name;
    private readonly byte[] _file;
    private int _received;
    private int _idleTicks;
    private int _ticks;
    private bool _isRefused;
    private SchematicLoad _check;

    internal SchematicUpload(ServerPlayer player, SchematicTableBlockEntity table, string name, int size)
    {
        Player = player;
        _table = table;
        _name = name;
        _file = new byte[size];
    }

    internal ServerPlayer Player { get; }

    internal void Add(byte[] piece)
    {
        if (piece.Length == 0 || _received + piece.Length > _file.Length)
        {
            _isRefused = true;
            return;
        }

        Array.Copy(piece, 0, _file, _received, piece.Length);
        _received += piece.Length;
        _idleTicks = 0;
        if (_received == _file.Length)
            _check = SchematicLoad.Start(() => _file);
    }

    internal bool Advance()
    {
        if (_table.IsRemoved())
            return true;
        if (Player.Removed || _isRefused || ++_idleTicks > MostIdleTicks)
        {
            _table.Finish(ItemInstance.Empty);
            return true;
        }

        if (_check is { IsDone: true })
        {
            Finish(_check.Template);
            return true;
        }

        if (++_ticks % SyncTicks == 0)
            _table.Advance((float)_received / _file.Length);
        return false;
    }

    private void Finish(SchematicTemplate template)
    {
        if (template == null)
        {
            PlayerNotice.Tell(Player, BrokenKey);
            _table.Finish(ItemInstance.Empty);
            return;
        }

        SchematicKey key = ServerSchematics.Keep(Player.GetUUID(), _name, _file);
        _table.Finish(Blueprint.Of(key, template.Size).MakeItem());
    }
}
