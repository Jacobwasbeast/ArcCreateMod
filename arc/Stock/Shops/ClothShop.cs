using System;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Logistics.Filters;
using ArcCreate.Notices;
using ArcCreate.Packages.Orders;
using ArcCreate.Settings;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Requesters;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Blocks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;
using ConsolesForever.Sounds;

namespace ArcCreate.Stock.Shops;

internal sealed class ClothShop
{
    private const string RequestTag = "RequestData";
    private const string OwnerTag = "OwnerUUID";
    private const string PriceTag = "Filter";
    private const string KeyPrefix = "create.stock_keeper.";
    private const int MostAmount = 100;
    private const int HotbarSlots = 9;
    private const float Volume = 0.5f;
    private const float PageVolume = 1.0f;
    private const float PagePitch = 1.5f;

    private static readonly NumberRange s_amounts = new("create.table_cloth.price_per_order",
        "create.table_cloth.amount", MostAmount);

    private readonly TableClothBlockEntity _cloth;
    private ProgrammedOrder _programmed = ProgrammedOrder.Empty;
    private string _owner = "";

    internal ClothShop(TableClothBlockEntity cloth)
    {
        _cloth = cloth;
    }

    internal bool IsOpen => !Order.IsEmpty;
    internal PackageOrder Order => _programmed.Order;
    internal ItemFilter Price { get; } = new(PriceTag);
    internal NumberSetting Amount { get; } = new(s_amounts, 1);

    internal bool IsOwnedBy(Player player) => _owner.Length == 0 || _owner == player.GetUUID();

    internal void Open(ProgrammedOrder programmed, Player player)
    {
        _programmed = programmed;
        _owner = player.GetUUID();
    }

    internal int CountTrades(ShoppingList others)
    {
        if (FindTicker() is not { } ticker)
            return 0;
        ItemSummary stock = StockSummaries.GetRecent(ticker.Network);
        ItemSummary taken = others?.SumGoods(_cloth.Level, _cloth.Pos) ?? ItemSummary.Empty;
        int trades = int.MaxValue;
        foreach (CountedItem item in Order.Stacks)
            if (item.Count > 0)
                trades = Math.Min(trades, (stock.CountOf(item.Stack) - taken.CountOf(item.Stack)) / item.Count);
        return Math.Max(0, trades);
    }

    internal void Sell(Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        ShoppingList carried = FindList(player);
        if (!held.IsEmpty() && carried == null)
            Refuse(player, "shopping_list_empty_hand");
        else if (Price.Item.IsEmpty())
            Refuse(player, "no_price_set");
        else if (FindTicker() is not { } ticker || !StockKeepers.IsPresent(_cloth.Level, ticker.Pos))
            Refuse(player, "keeper_missing");
        else if (CountTrades(carried) is var trades && trades == 0)
            Refuse(player, "out_of_stock");
        else
            WriteList(player, ticker, carried, trades);
    }

    internal ItemInstance MakeItem(Block cloth)
    {
        var item = new ItemInstance(cloth);
        _programmed.Write(item);
        return item;
    }

    internal void Load(CompoundTag tag)
    {
        _programmed = tag.Contains(RequestTag)
            ? ProgrammedOrder.Load(tag.GetCompound(RequestTag))
            : ProgrammedOrder.Empty;
        _owner = tag.GetString(OwnerTag);
        Price.Load(tag);
        Amount.Load(tag);
    }

    internal void Save(CompoundTag tag)
    {
        if (!IsOpen)
            return;
        tag.Put(RequestTag, _programmed.Save());
        tag.PutString(OwnerTag, _owner);
        Price.Save(tag);
        Amount.Save(tag);
    }

    private static ShoppingList FindList(Player player)
    {
        ShoppingList found = ShoppingList.Read(player.GetMainHandItem());
        for (uint slot = 0; found == null && slot < HotbarSlots; slot++)
            found = ShoppingList.Read(player.Inventory.GetItem(slot));
        return found;
    }

    private static void TakeLists(Player player)
    {
        for (uint slot = 0; slot < HotbarSlots; slot++)
            if (player.Inventory.GetItem(slot).GetItem() is ShoppingListItem)
                player.Inventory.SetItem(slot, ItemInstance.Empty);
    }

    private TickerBlockEntity FindTicker()
    {
        return _programmed.IsConnected && _cloth.Level.HasChunkAt(_programmed.Ticker.Pos)
            ? _cloth.Level.GetBlockEntity(_programmed.Ticker.Pos) as TickerBlockEntity
            : null;
    }

    private void WriteList(Player player, TickerBlockEntity ticker, ShoppingList carried, int trades)
    {
        Level level = _cloth.Level;
        BlockPos pos = _cloth.Pos;
        bool isSame = carried != null && carried.Owner == _owner && carried.Network == ticker.Network;
        ShoppingList list = isSame ? carried : new ShoppingList(_owner, ticker.Network);
        int bought = list.CountAt(pos);
        list.Set(pos, Math.Min(trades, bought + 1));
        list.Address = _programmed.Address;
        if (bought >= trades)
        {
            PlayerNotice.Tell(player, KeyPrefix + "limited_stock");
        }
        else
        {
            StockSounds.Confirm(level, pos, Volume);
            if (!isSame)
            {
                PlayerNotice.Tell(player, KeyPrefix + "use_list_to_add_purchases");
                StockSounds.Play(level, pos, SoundEvents.BookPageTurn, PageVolume, PagePitch);
            }
        }

        TakeLists(player);
        if (player.GetMainHandItem().IsEmpty())
            player.SetItemInHand(InteractionHand.MainHand, list.ToItem());
        else
            player.Inventory.PlaceItemBackInInventory(level, list.ToItem());
    }

    private void Refuse(Player player, string reason)
    {
        PlayerNotice.Tell(player, KeyPrefix + reason);
        StockSounds.Deny(_cloth.Level, _cloth.Pos, Volume);
    }
}
