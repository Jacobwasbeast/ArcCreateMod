using System.Collections.Generic;
using ArcCreate.Logistics.Filters.Attributes;
using ArcCreate.Logistics.Filters.Menus;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class AttributeFilterItem : FilterItem
{
    protected override string SettingsTag => AttributeFilter.ChoicesTag;

    internal override FilterTest MakeTest(ItemInstance filter) => new AttributeTest(new AttributeFilter(filter));

    internal override FilterMenu MakeMenu(Inventory inventory, ItemInstance filter)
    {
        return new AttributeFilterMenu(inventory, filter);
    }

    protected override string GetModeKey(ItemInstance filter)
    {
        return FilterText.GetModeKey(new AttributeFilter(filter).Mode);
    }

    protected override void FindEntries(ItemInstance filter, List<string> entries)
    {
        foreach (AttributeChoice choice in new AttributeFilter(filter).Choices)
            entries.Add(choice.Describe());
    }
}
