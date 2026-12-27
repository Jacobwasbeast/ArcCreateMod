using System.Collections.Generic;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class ListFilterItem : FilterItem
{
    protected override string SettingsTag => ListFilter.ItemsTag;

    internal override FilterTest MakeTest(ItemInstance filter) => new ListTest(new ListFilter(filter));

    internal override FilterMenu MakeMenu(Inventory inventory, ItemInstance filter)
    {
        return new ListFilterMenu(inventory, filter);
    }

    protected override string GetModeKey(ItemInstance filter)
    {
        return FilterText.GetListKey(new ListFilter(filter).Denies);
    }

    protected override void FindEntries(ItemInstance filter, List<string> entries)
    {
        foreach (ItemInstance entry in new ListFilter(filter).FindEntries())
            entries.Add(entry.GetHoverName());
    }
}
