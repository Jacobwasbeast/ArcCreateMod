using System;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PipeStreams
{
    internal ShownStream[] All { get; private set; } = Array.Empty<ShownStream>();

    internal ShownStream At(Direction side)
    {
        foreach (ShownStream stream in All)
            if (stream.Side == side)
                return stream;
        return null;
    }

    internal void Tick(Level level, BlockPos pos)
    {
        foreach (ShownStream stream in All)
            stream.Tick(level, pos);
    }

    internal void Load(CompoundTag tag)
    {
        ListTag streams = tag.GetList(ShownStream.ListName, Tag.TagCompound);
        All = streams.Size() == 0 ? Array.Empty<ShownStream>() : new ShownStream[streams.Size()];
        for (int i = 0; i < All.Length; i++)
            All[i] = new ShownStream(streams.GetCompound(i));
    }
}
