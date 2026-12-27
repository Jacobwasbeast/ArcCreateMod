using System.Collections.Generic;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal sealed class NumberCopy : CopiedSetting
{
    private const string ValueTag = "Value";

    internal override bool IsOn(BlockEntity entity, Direction side) => entity is INumbered;

    internal override void Copy(BlockEntity entity, Direction side, CompoundTag values)
    {
        NumberSetting number = ((INumbered)entity).Number;
        Open(values, number.Range.CopyKey).PutInt(ValueTag, number.Value);
    }

    internal override bool CanPaste(CompoundTag values, BlockEntity entity, Direction side)
    {
        return Has(values, ((INumbered)entity).Number.Range.CopyKey, ValueTag);
    }

    internal override bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player)
    {
        var numbered = (INumbered)entity;
        BlockNumbers.Set(entity.Level, entity.GetBlockPos(), new List<INumbered> { numbered },
            values.GetCompound(numbered.Number.Range.CopyKey).GetInt(ValueTag));
        return true;
    }
}
