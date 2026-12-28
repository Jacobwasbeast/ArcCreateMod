using System;
using ArcCreate.Schematics.Files;
using ArcCreate.Schematics.Templates;

namespace ArcCreate.Rendering.Schematics;

internal sealed class SchematicDownload
{
    private byte[] _file;
    private int _received;
    private SchematicLoad _load;

    internal bool IsRefused { get; private set; }
    internal bool IsFailed => IsRefused || _load is { IsDone: true, Template: null };
    internal SchematicTemplate Template => _load?.Template;

    internal void Add(int size, int start, byte[] piece)
    {
        if (_load != null || IsRefused)
            return;
        if (size <= 0 || size > SchematicLimits.LargestFile || start != _received || start + piece.Length > size)
        {
            IsRefused = true;
            return;
        }

        _file ??= new byte[size];
        Array.Copy(piece, 0, _file, start, piece.Length);
        _received += piece.Length;
        if (_received < size)
            return;
        byte[] file = _file;
        _file = null;
        _load = SchematicLoad.Start(() => file);
    }
}
