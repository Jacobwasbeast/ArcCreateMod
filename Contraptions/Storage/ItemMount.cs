using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Contraptions.Storage;

internal class ItemMount
{
    private static readonly Dictionary<Block, ItemMount> s_mounts = new();

    internal ItemMount(int slots)
    {
        Slots = slots;
    }

    internal virtual int Slots { get; }
    internal bool IsShared { get; init; } = true;
    internal bool IsShown { get; init; }
    internal bool HoldsFuel { get; init; } = true;

    internal static void Register(Block block, ItemMount mount) => s_mounts[block] = mount;

    internal static ItemMount Of(BlockState state)
    {
        return s_mounts.TryGetValue(state.GetBlock(), out ItemMount mount) ? mount : null;
    }

    internal virtual void Load(CompoundTag data, NonNullList<ItemInstance> items)
    {
        ContainerHelper.LoadAllItems(data, items);
    }

    internal virtual void OnChanged(CompoundTag data, NonNullList<ItemInstance> items)
    {
    }
    internal virtual bool CanPlace(CompoundTag data, IContainer items, int slot, ItemInstance stack) => true;

    internal virtual void Save(CompoundTag data, NonNullList<ItemInstance> items)
    {
        ContainerHelper.SaveAllItems(data, items);
    }
}
