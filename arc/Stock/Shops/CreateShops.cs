using ConsolesForever.Items;

namespace ArcCreate.Stock.Shops;

internal static class CreateShops
{
    internal static Item ShoppingList { get; private set; }

    internal static void Register()
    {
        ShoppingList = new ShoppingListItem();
        CreateRegistry.AddItem("shopping_list", ShoppingList);
        ShopPackets.Register();
    }
}
