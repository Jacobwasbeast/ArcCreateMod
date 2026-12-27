using System;
using System.Collections.Generic;
using ArcCreate.Schematics.Printing;
using ArcCreate.Schematics.Templates;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Nbt;

namespace ArcCreate.Ponder.Levels;

internal static class SceneBlockData
{
    private const string SpeedTag = "Speed";

    private static readonly Dictionary<string, Action<CompoundTag, CompoundTag>> s_readers = new()
    {
        ["fluid_tank"] = SavedTankData.ReadTank,
        ["creative_fluid_tank"] = SavedTankData.ReadTank,
        ["item_vault"] = SavedTankData.ReadShape,
        ["spout"] = SavedTankData.ReadSpout,
        ["hose_pulley"] = SavedTankData.ReadPulley,
        ["chain_conveyor"] = SavedPackageData.ReadConveyor,
        ["package_frogport"] = SavedPackageData.ReadPort,
        ["factory_gauge"] = SavedPackageData.ReadGauge,
        ["track_joint"] = SavedTrackData.ReadJoint,
        ["track_signal"] = SavedTrackData.ReadSignal,
        ["track_station"] = SavedTrackData.ReadTarget
    };

    private static readonly SchematicPlacement s_unturned = new(BlockPos.Zero, Rotation.None, Mirror.None);

    internal static CompoundTag Convert(Block block, CompoundTag saved)
    {
        if (!BlockData.IsOwn(block))
            return saved;
        CompoundTag data = BlockData.Take(block, saved, s_unturned) ?? new CompoundTag();
        if (saved.Contains(SpeedTag))
            data.PutFloat(SpeedTag, saved.GetFloat(SpeedTag));
        if (s_readers.TryGetValue(Block.BlockRegistry.GetKey(block).Path, out Action<CompoundTag, CompoundTag> read))
            read(saved, data);
        return data;
    }
}
