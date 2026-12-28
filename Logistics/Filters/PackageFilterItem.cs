using System.Collections.Generic;
using ArcCreate.Logistics.Filters.Menus;
using ArcCreate.Packages;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal sealed class PackageFilterItem : FilterItem
{
    private const string AddressedKey = "arccreate.filter.addressed_to";

    internal override string SettingsTag => PackageAddress.AddressTag;

    internal override FilterTest MakeTest(ItemInstance filter) => new PackageTest(PackageAddress.Read(filter));

    internal override FilterMenu MakeMenu(Inventory inventory, ItemInstance filter)
    {
        return new PackageFilterMenu(inventory, filter);
    }

    protected override string GetModeKey(ItemInstance filter) => AddressedKey;

    protected override void FindEntries(ItemInstance filter, List<string> entries)
    {
        string address = PackageAddress.Read(filter);
        if (!string.IsNullOrWhiteSpace(address))
            entries.Add(address);
    }
}
