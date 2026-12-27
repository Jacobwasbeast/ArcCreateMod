using System.Collections.Generic;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Util;

namespace ArcCreate.Logistics.Filters;

internal sealed class ListFilter
{
    internal const int Size = 18;
    internal const string ItemsTag = "Items";
    private const string RespectsDataTag = "RespectNBT";
    private const string DeniesTag = "Blacklist";

    internal ListFilter(ItemInstance filter)
    {
        if (filter.Tag is not { } tag)
            return;
        ContainerHelper.LoadAllItems(tag, Items);
        RespectsData = tag.GetBoolean(RespectsDataTag);
        Denies = tag.GetBoolean(DeniesTag);
    }

    internal NonNullList<ItemInstance> Items { get; } = NonNullList<ItemInstance>.WithSize(Size, ItemInstance.Empty);
    internal bool RespectsData { get; set; }
    internal bool Denies { get; set; }

    internal List<ItemInstance> FindEntries()
    {
        var entries = new List<ItemInstance>();
        for (uint slot = 0; slot < Size; slot++)
            if (!Items.OpIndex(slot).IsEmpty())
                entries.Add(Items.OpIndex(slot));
        return entries;
    }

    internal void Save(ItemInstance filter)
    {
        CompoundTag tag = filter.Tag ?? new CompoundTag();
        tag.Remove(ItemsTag);
        ContainerHelper.SaveAllItems(tag, Items, false);
        tag.PutBoolean(RespectsDataTag, RespectsData);
        tag.PutBoolean(DeniesTag, Denies);
        filter.SetTag(tag);
    }
}
