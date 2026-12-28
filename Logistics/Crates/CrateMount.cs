using ArcCreate.Contraptions.Storage;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Logistics.Crates;

internal sealed class CrateMount : ItemMount
{
    internal CrateMount() : base(EndlessStock.Slots)
    {
    }

    internal override void Load(CompoundTag data, NonNullList<ItemInstance> items)
    {
        var filter = new ItemFilter(CreativeCrateBlockEntity.FilterTag);
        filter.Load(data);
        EndlessStock.Fill(items, filter.Item);
    }

    internal override void OnChanged(CompoundTag data, NonNullList<ItemInstance> items) => Load(data, items);

    internal override void Save(CompoundTag data, NonNullList<ItemInstance> items)
    {
    }
}
