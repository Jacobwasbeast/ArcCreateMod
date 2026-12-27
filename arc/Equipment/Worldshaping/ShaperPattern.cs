using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Equipment.Worldshaping;

internal sealed class ShaperPattern
{
    private readonly Func<BlockPos, Random, bool> _leavesOut;

    private ShaperPattern(string id, Func<BlockPos, Random, bool> leavesOut)
    {
        Id = id;
        NameKey = "create.gui.terrainzapper.pattern." + id;
        _leavesOut = leavesOut;
    }

    internal static ShaperPattern Solid { get; } = new("solid", (pos, random) => false);

    internal static ShaperPattern[] All { get; } =
    {
        Solid,
        new("checkered", (pos, random) => IsEven(pos)),
        new("inversecheckered", (pos, random) => !IsEven(pos)),
        new("chance25", (pos, random) => random.NextBoolean() || random.NextBoolean()),
        new("chance50", (pos, random) => random.NextBoolean()),
        new("chance75", (pos, random) => random.NextBoolean() && random.NextBoolean())
    };

    internal string Id { get; }
    internal string NameKey { get; }

    internal static ShaperPattern Find(string id)
    {
        foreach (ShaperPattern pattern in All)
            if (pattern.Id == id)
                return pattern;
        return null;
    }

    internal void Thin(List<BlockPos> positions, Random random)
    {
        positions.RemoveAll(pos => _leavesOut(pos, random));
    }

    private static bool IsEven(BlockPos pos) => (pos.X + pos.Y + pos.Z) % 2 == 0;
}
