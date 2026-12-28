using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Notices;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Shops;

internal static class CashRegister
{
    private const string KeyPrefix = "create.stock_keeper.";

    internal static void CheckOut(Player player, TickerBlockEntity ticker)
    {
        if (ShoppingList.Read(player.GetMainHandItem()) is not { } list)
            return;
        Level level = ticker.Level;
        ItemSummary goods = list.SumGoods(level);
        ItemSummary costs = list.SumCosts(level);
        if (ticker.Network != list.Network)
            Refuse(player, "wrong_network");
        else if (!IsInStock(ticker, goods))
            Refuse(player, "stock_level_too_low");
        else if (!HasRoom(ticker, costs))
            Refuse(player, "cash_register_full");
        else if (!CanAfford(player, costs))
            Refuse(player, "too_broke");
        else
            Trade(player, ticker, list, goods, costs);
    }

    internal static int CountCarried(Player player, CountedItem cost)
    {
        int carried = 0;
        for (uint slot = 0; slot < Inventory.InventorySize; slot++)
            if (cost.Is(player.Inventory.GetItem(slot)))
                carried += player.Inventory.GetItem(slot).GetCount();
        return carried;
    }

    private static bool IsInStock(TickerBlockEntity ticker, ItemSummary goods)
    {
        StockSummaries.Renew(ticker.Network);
        ItemSummary stock = StockSummaries.GetRecent(ticker.Network);
        foreach (CountedItem item in goods.All)
            if (stock.CountOf(item.Stack) < item.Count)
                return false;
        return true;
    }

    private static bool HasRoom(TickerBlockEntity ticker, ItemSummary costs)
    {
        int slots = 0;
        foreach (CountedItem cost in costs.All)
            slots += (cost.Count + cost.Stack.GetMaxStackSize() - 1) / cost.Stack.GetMaxStackSize();
        for (uint slot = 0; slot < ticker.Payments.GetContainerSize(); slot++)
            if (ticker.Payments.GetItem(slot).IsEmpty())
                slots--;
        return slots <= 0;
    }

    private static bool CanAfford(Player player, ItemSummary costs)
    {
        foreach (CountedItem cost in costs.All)
            if (CountCarried(player, cost) < cost.Count)
                return false;
        return true;
    }

    private static void Trade(Player player, TickerBlockEntity ticker, ShoppingList list, ItemSummary goods,
        ItemSummary costs)
    {
        foreach (CountedItem cost in costs.All)
            Pay(player, ticker, cost);
        player.SetItemInHand(InteractionHand.MainHand, ItemInstance.Empty);
        ticker.Order(PackageOrder.OfItems(new List<CountedItem>(goods.ByCount)), list.Address);
        if (!goods.IsEmpty)
            StockSounds.Play(ticker.Level, ticker.Pos, StockSounds.Trade);
    }

    private static void Pay(Player player, TickerBlockEntity ticker, CountedItem cost)
    {
        int owed = cost.Count;
        for (uint slot = 0; owed > 0 && slot < Inventory.InventorySize; slot++)
        {
            ItemInstance stack = player.Inventory.GetItem(slot);
            if (!cost.Is(stack))
                continue;
            int paid = Math.Min(owed, stack.GetCount());
            stack.Shrink(paid);
            owed -= paid;
        }

        using Transaction transaction = Transaction.OpenOuter();
        ticker.Storage.Insert(ItemVariant.Of(cost.Stack), cost.Count, transaction);
        transaction.Commit();
    }

    private static void Refuse(Player player, string reason)
    {
        PlayerNotice.Tell(player, KeyPrefix + reason);
        StockSounds.Deny(player.Level, player.GetCommandSenderBlockPosition());
    }
}
