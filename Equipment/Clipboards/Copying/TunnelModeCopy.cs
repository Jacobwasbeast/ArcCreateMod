using ArcCreate.Logistics.Tunnels;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal sealed class TunnelModeCopy : CopiedSetting
{
    private const string ValueTag = "Value";

    internal override bool IsOn(BlockEntity entity, Direction side) => entity is BrassTunnelBlockEntity;

    internal override void Copy(BlockEntity entity, Direction side, CompoundTag values)
    {
        Open(values, CopyKeys.TunnelMode).PutInt(ValueTag, ((BrassTunnelBlockEntity)entity).Mode.Id);
    }

    internal override bool CanPaste(CompoundTag values, BlockEntity entity, Direction side)
    {
        return Has(values, CopyKeys.TunnelMode, ValueTag);
    }

    internal override bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player)
    {
        ((BrassTunnelBlockEntity)entity).ChangeMode(
            TunnelMode.Get(values.GetCompound(CopyKeys.TunnelMode).GetInt(ValueTag)));
        return true;
    }
}
