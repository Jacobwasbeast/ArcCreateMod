using System;
using System.Collections.Generic;
using ArcCreate.Redstone.DisplayLinks.Sources;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.DisplayLinks;

internal static class DisplaySources
{
    private static readonly Dictionary<string, DisplaySource> s_byName = new();
    private static readonly Dictionary<Block, List<DisplaySource>> s_byBlock = new();
    private static readonly Dictionary<ulong, List<DisplaySource>> s_byEntity = new();

    internal static void Add(Block block, DisplaySource source) => Add(s_byBlock, block, source);

    internal static void Add(ulong blockEntityType, DisplaySource source) => Add(s_byEntity, blockEntityType, source);

    internal static DisplaySource Find(string name) => s_byName.GetValueOrDefault(name);

    internal static IReadOnlyList<DisplaySource> At(Level level, BlockPos pos)
    {
        if (s_byBlock.TryGetValue(level.GetBlockState(pos).GetBlock(), out List<DisplaySource> sources))
            return sources;
        return level.GetBlockEntity(pos) is { } entity && s_byEntity.TryGetValue(entity.GetType(), out sources)
            ? sources
            : Array.Empty<DisplaySource>();
    }

    private static void Add<T>(Dictionary<T, List<DisplaySource>> sources, T key, DisplaySource source)
    {
        s_byName[source.Name] = source;
        if (!sources.TryGetValue(key, out List<DisplaySource> list))
            sources[key] = list = new List<DisplaySource>();
        list.Add(source);
    }
}
