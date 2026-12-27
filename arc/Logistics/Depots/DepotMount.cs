using ArcCreate.Contraptions.Storage;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util;
using ConsolesForever.Util.Math;

namespace ArcCreate.Logistics.Depots;

internal sealed class DepotMount : ItemMount
{
    private static readonly Random s_random = new();

    internal DepotMount() : base(1)
    {
        IsShown = true;
    }

    internal override void Load(CompoundTag data, NonNullList<ItemInstance> items)
    {
        items.Set(0, DepotBlockEntity.LoadHeld(data));
    }

    internal override void Save(CompoundTag data, NonNullList<ItemInstance> items)
    {
        DepotBlockEntity.SaveHeld(data, items[0], s_random);
    }
}
