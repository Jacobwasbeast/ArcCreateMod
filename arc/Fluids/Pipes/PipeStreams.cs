using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PipeStreams
{
    private ShownStream[] _streams = Array.Empty<ShownStream>();

    internal void Tick(Level level, BlockPos pos)
    {
        foreach (ShownStream stream in _streams)
            stream.Tick(level, pos);
    }

    internal void Load(CompoundTag tag)
    {
        ListTag streams = tag.GetList(ShownStream.ListName, Tag.TagCompound);
        _streams = streams.Size() == 0 ? Array.Empty<ShownStream>() : new ShownStream[streams.Size()];
        for (int i = 0; i < _streams.Length; i++)
            _streams[i] = new ShownStream(streams.GetCompound(i));
    }
}
