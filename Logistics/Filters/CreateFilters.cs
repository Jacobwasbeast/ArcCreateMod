using Arc.Api.Recipes;
using Arc.Api.ScreenHandler;
using Arc.Api.Util;
using ArcCreate.Logistics.Filters.Menus;

namespace ArcCreate.Logistics.Filters;

internal static class CreateFilters
{
    internal static ScreenHandlerType<ListFilterMenu> ListMenuType { get; private set; }
    internal static ScreenHandlerType<AttributeFilterMenu> AttributeMenuType { get; private set; }
    internal static ScreenHandlerType<PackageFilterMenu> PackageMenuType { get; private set; }

    internal static void Register()
    {
        CreateRegistry.AddItem("filter", new ListFilterItem());
        CreateRegistry.AddItem("attribute_filter", new AttributeFilterItem());
        CreateRegistry.AddItem("package_filter", new PackageFilterItem());
        ListMenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "filter"),
            (syncId, inventory, buffer) => new ListFilterMenu(inventory, buffer.ReadItemStack()));
        AttributeMenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "attribute_filter"),
            (syncId, inventory, buffer) => new AttributeFilterMenu(inventory, buffer.ReadItemStack()));
        PackageMenuType = ScreenHandlerRegistry.RegisterExtended(new Identifier(CreateMod.Id, "package_filter"),
            (syncId, inventory, buffer) => new PackageFilterMenu(inventory, buffer.ReadItemStack()));
        FilterPackets.Register();
        CraftingRecipeTypeRegistry.Register(new Identifier(CreateMod.Id, "item_copying"),
            json => new FilterCopyRecipe());
    }
}
