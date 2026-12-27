using System.Collections.Generic;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Packages.Orders;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Shops;

internal sealed class ShoppingList
{
    private const string ListTag = "ShoppingList";
    private const string AddressTag = "ShoppingListAddress";
    private const string PurchasesTag = "purchases";
    private const string OwnerTag = "shop_owner";
    private const string NetworkTag = "shop_network";
    private const string ShopTag = "pos";
    private const string CountTag = "count";
    private const int CompoundTagType = 10;

    private readonly List<Purchase> _purchases = new();

    internal ShoppingList(string owner, long network)
    {
        Owner = owner;
        Network = network;
    }

    internal string Owner { get; }
    internal long Network { get; }
    internal string Address { get; set; } = "";

    internal static ShoppingList Read(ItemInstance stack)
    {
        if (stack.GetItem() is not ShoppingListItem || stack.GetTagElement(ListTag) is not CompoundTag tag)
            return null;
        var list = new ShoppingList(tag.GetString(OwnerTag), tag.GetLong(NetworkTag))
        {
            Address = stack.Tag.GetString(AddressTag)
        };
        ListTag purchases = tag.GetList(PurchasesTag, CompoundTagType);
        for (int i = 0; i < purchases.Size(); i++)
        {
            CompoundTag purchase = purchases.GetCompound(i);
            list._purchases.Add(new Purchase(BlockPos.DecompressBlockPos(purchase.GetLong(ShopTag)),
                purchase.GetInt(CountTag)));
        }

        return list;
    }

    internal ItemInstance ToItem()
    {
        var purchases = new ListTag();
        foreach (Purchase purchase in _purchases)
        {
            var entry = new CompoundTag();
            entry.PutLong(ShopTag, purchase.Shop.CompressBlockPos());
            entry.PutInt(CountTag, purchase.Count);
            purchases.Add(entry);
        }

        var tag = new CompoundTag();
        tag.PutString(OwnerTag, Owner);
        tag.PutLong(NetworkTag, Network);
        tag.Put(PurchasesTag, purchases);
        var stack = new ItemInstance(CreateShops.ShoppingList);
        stack.AddTagElement(ListTag, tag);
        stack.Tag.PutString(AddressTag, Address);
        return stack;
    }

    internal int CountAt(BlockPos shop)
    {
        int index = _purchases.FindIndex(purchase => purchase.Shop == shop);
        return index < 0 ? 0 : _purchases[index].Count;
    }

    internal void Set(BlockPos shop, int count)
    {
        int index = _purchases.FindIndex(purchase => purchase.Shop == shop);
        if (index < 0)
            _purchases.Add(new Purchase(shop, count));
        else
            _purchases[index] = new Purchase(shop, count);
    }

    internal ItemSummary SumGoods(Level level, BlockPos? skipped = null)
    {
        var goods = new ItemSummary();
        foreach (Purchase purchase in _purchases)
            if (purchase.Shop != skipped && FindShop(level, purchase) is { } shop)
                foreach (CountedItem item in shop.Order.Stacks)
                    goods.Add(item.Stack, item.Count * purchase.Count);
        return goods;
    }

    internal ItemSummary SumCosts(Level level)
    {
        var costs = new ItemSummary();
        foreach (Purchase purchase in _purchases)
            if (FindShop(level, purchase) is { } shop && !shop.Price.Item.IsEmpty())
                costs.Add(shop.Price.Item, shop.Amount.Value * purchase.Count);
        return costs;
    }

    private static ClothShop FindShop(Level level, Purchase purchase)
    {
        return (level.GetBlockEntity(purchase.Shop) as TableClothBlockEntity)?.Shop;
    }
}
