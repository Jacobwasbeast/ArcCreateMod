using ArcCreate.Redstone.Links;
using ArcCreate.Settings;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal sealed class FrequencyCopy : CopiedSetting
{
    private const string FirstTag = "First";
    private const string SecondTag = "Last";

    internal override bool IsOn(BlockEntity entity, Direction side) => entity is RedstoneLinkBlockEntity;

    internal override void Copy(BlockEntity entity, Direction side, CompoundTag values)
    {
        CompoundTag tag = Open(values, CopyKeys.Frequencies);
        FrequencyPair frequencies = ((RedstoneLinkBlockEntity)entity).Frequencies;
        frequencies.First.Save(tag, FirstTag);
        frequencies.Second.Save(tag, SecondTag);
    }

    internal override bool CanPaste(CompoundTag values, BlockEntity entity, Direction side)
    {
        return values.Contains(CopyKeys.Frequencies);
    }

    internal override bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player)
    {
        var link = (RedstoneLinkBlockEntity)entity;
        CompoundTag tag = values.GetCompound(CopyKeys.Frequencies);
        link.SetFrequency(true, Frequency.Load(tag, FirstTag));
        link.SetFrequency(false, Frequency.Load(tag, SecondTag));
        return true;
    }
}
