using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ArcCreate.Schematics.Files;

namespace ArcCreate.Schematics.Templates;

internal sealed class SchematicLoad
{
    private readonly Func<byte[]> _read;
    private SchematicTemplate _template;
    private int _isDone;

    private SchematicLoad(Func<byte[]> read)
    {
        _read = read;
    }

    internal bool IsDone => Volatile.Read(ref _isDone) != 0;
    internal SchematicTemplate Template => IsDone ? _template : null;

    internal static SchematicLoad Start(Func<byte[]> read)
    {
        var load = new SchematicLoad(read);
        Task.Run(load.Run);
        return load;
    }

    private void Run()
    {
        try
        {
            if (_read() is { } file && file.Length <= SchematicLimits.LargestFile)
                _template = SchematicReader.Read(file);
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidCastException
                                          or IndexOutOfRangeException or ArgumentException)
        {
            _template = null;
        }

        Volatile.Write(ref _isDone, 1);
    }
}
