using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Core;
using ConsolesForever.Packs;

namespace ArcCreate.Ponder.Levels;

internal sealed class SceneLoad
{
    private readonly string _name;
    private SceneStructure _structure;
    private int _isDone;

    private SceneLoad(string name)
    {
        _name = name;
    }

    internal bool IsDone => Volatile.Read(ref _isDone) != 0;
    internal SceneStructure Structure => IsDone ? _structure : null;

    internal static SceneLoad Start(string name)
    {
        var load = new SceneLoad(name);
        Task.Run(load.Run);
        return load;
    }

    private void Run()
    {
        try
        {
            var file = new List<byte>();
            if (JavaResourcePack.JavaAssetRead(new ResourceLocation(CreateMod.Id, _name).FileKey("ponder", ".nbt"),
                    file, true))
                _structure = new SceneStructure(SchematicReader.Read(file.ToArray()));
        }
        catch (Exception error) when (error is IOException or InvalidDataException or InvalidCastException
                                          or IndexOutOfRangeException or ArgumentException)
        {
            _structure = null;
        }

        Volatile.Write(ref _isDone, 1);
    }
}
