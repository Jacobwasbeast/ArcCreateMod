using System.Collections.Generic;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal static class CopiedSettings
{
    private static readonly List<CopiedSetting> s_all = new();

    internal static void Register(CopiedSetting setting) => s_all.Add(setting);

    internal static bool IsOn(BlockEntity entity, Direction side)
    {
        foreach (CopiedSetting setting in s_all)
            if (setting.IsOn(entity, side))
                return true;
        return false;
    }

    internal static CompoundTag Copy(BlockEntity entity, Direction side)
    {
        var values = new CompoundTag();
        foreach (CopiedSetting setting in s_all)
            if (setting.IsOn(entity, side))
                setting.Copy(entity, side, values);
        return values;
    }

    internal static bool CanPaste(CompoundTag values, BlockEntity entity, Direction side)
    {
        foreach (CopiedSetting setting in s_all)
            if (setting.IsOn(entity, side) && setting.CanPaste(values, entity, side))
                return true;
        return false;
    }

    internal static bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player)
    {
        bool isPasted = false;
        foreach (CopiedSetting setting in s_all)
            if (setting.IsOn(entity, side) && setting.CanPaste(values, entity, side))
                isPasted |= setting.Paste(values, entity, side, player);
        return isPasted;
    }
}
