using Arc.Api.ScreenHandler;
using ArcCreate.Packages;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Filters.Menus;

public sealed class PackageFilterMenu : FilterMenu
{
    internal PackageFilterMenu(Inventory inventory, ItemInstance filter) : base(inventory, filter,
        new SimpleContainer("", 0))
    {
        Address = PackageAddress.Read(filter);
    }

    internal string Address { get; set; }

    public override ScreenHandlerTypeBase GetHandlerType() => CreateFilters.PackageMenuType;

    private protected override void AddGhost(ItemInstance stack)
    {
    }

    private protected override void Clear() => Address = "";

    private protected override void Save(ItemInstance filter) => PackageAddress.Write(filter, Address);
}
