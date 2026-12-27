using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Multiblocks;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Ponder.Levels;

internal static class SceneMachines
{
    private static readonly HashSet<ulong> s_performing = new();

    internal static void Register()
    {
        s_performing.Add(CreateMod.BeltType.GetGameType());
    }

    internal static bool Performs(BlockEntity entity) => s_performing.Contains(entity.GetType());

    internal static bool Assembles(BlockEntity entity) => entity is MultiblockEntity or BeltBlockEntity;
}
