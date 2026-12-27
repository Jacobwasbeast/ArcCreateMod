using System;
using System.Collections.Generic;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

internal static class PortTargets
{
    private static readonly Dictionary<string, Func<CompoundTag, PortTarget>> s_kinds = new();

    internal static void Add(string kind, Func<CompoundTag, PortTarget> load) => s_kinds.Add(kind, load);

    internal static PortTarget Load(CompoundTag tag)
    {
        return s_kinds.TryGetValue(tag.GetString(PortTarget.KindTag), out Func<CompoundTag, PortTarget> load)
            ? load(tag)
            : null;
    }
}
