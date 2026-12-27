using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Clipboards.Copying;

internal abstract class CopiedSetting
{
    internal abstract bool IsOn(BlockEntity entity, Direction side);

    internal abstract void Copy(BlockEntity entity, Direction side, CompoundTag values);

    internal abstract bool CanPaste(CompoundTag values, BlockEntity entity, Direction side);

    internal abstract bool Paste(CompoundTag values, BlockEntity entity, Direction side, Player player);

    protected static bool Has(CompoundTag values, string key, string name)
    {
        return values.Contains(key) && values.GetCompound(key).Contains(name);
    }

    protected static CompoundTag Open(CompoundTag values, string key)
    {
        if (!values.Contains(key))
            values.Put(key, new CompoundTag());
        return values.GetCompound(key);
    }
}
