using System.Collections.Generic;
using ArcCreate.Redstone.DisplayLinks.Targets;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.DisplayLinks;

internal static class DisplayTargets
{
    private static readonly Dictionary<ulong, DisplayTarget> s_byEntity = new();

    internal static void Add(ulong blockEntityType, DisplayTarget target) => s_byEntity[blockEntityType] = target;

    internal static DisplayTarget At(Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is { } entity ? s_byEntity.GetValueOrDefault(entity.GetType()) : null;
    }
}
