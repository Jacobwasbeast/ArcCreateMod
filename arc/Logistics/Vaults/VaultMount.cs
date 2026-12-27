using System.Collections.Generic;
using ArcCreate.Contraptions.Storage;
using ArcCreate.Settings.Server;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Logistics.Vaults;

internal sealed class VaultMount : ItemMount
{
    internal VaultMount() : base(LogisticsSettings.VaultSlots.Value)
    {
    }

    internal override int Slots => LogisticsSettings.VaultSlots.Value;

    internal override void Load(CompoundTag data, NonNullList<ItemInstance> items)
    {
        List<ItemInstance> overflow = VaultOverflow.Load(data, items);
        VaultOverflow.Refill(items, overflow);
        VaultOverflow.Save(data, overflow);
    }
}
