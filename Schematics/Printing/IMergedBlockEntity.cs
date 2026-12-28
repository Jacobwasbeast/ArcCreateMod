using ConsolesForever.Nbt;

namespace ArcCreate.Schematics.Printing;

internal interface IMergedBlockEntity
{
    void Merge(CompoundTag data);
}
