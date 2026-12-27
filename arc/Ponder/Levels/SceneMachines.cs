using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Logistics;
using ArcCreate.Multiblocks;
using ConsolesForever.Blocks.BlockEntities;

namespace ArcCreate.Ponder.Levels;

internal static class SceneMachines
{
    private static readonly HashSet<ulong> s_performing = new();

    internal static void Register()
    {
        s_performing.Add(CreateMod.BeltType.GetGameType());
        s_performing.Add(CreateMod.DepotType.GetGameType());
        s_performing.Add(CreateMod.ChuteType.GetGameType());
        s_performing.Add(CreateLogistics.SmartChuteType.GetGameType());
        s_performing.Add(CreateMod.BrassTunnelType.GetGameType());
        s_performing.Add(CreateMod.PressType.GetGameType());
        s_performing.Add(CreateMod.MixerType.GetGameType());
        s_performing.Add(CreateMod.MillstoneType.GetGameType());
        s_performing.Add(CreateMachines.CrafterType.GetGameType());
        s_performing.Add(CreateLogistics.EjectorType.GetGameType());
    }

    internal static bool Performs(BlockEntity entity) => s_performing.Contains(entity.GetType());

    internal static bool Assembles(BlockEntity entity) => entity is MultiblockEntity or BeltBlockEntity;
}
