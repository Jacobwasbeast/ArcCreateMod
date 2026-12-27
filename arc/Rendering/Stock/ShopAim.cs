using Arc.Api.Client.Networking;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Logistics.Filters;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Shops;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Client;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Rendering.Stock;

internal sealed class ShopAim
{
    private const int AskInterval = 20;
    private const long Unseen = -AskInterval;
    private BlockPos _pos;
    private long _askAgainAt;
    private long _seenAt = Unseen;

    internal ClothShop Shop { get; private set; }
    internal ShoppingList List { get; private set; }
    internal int Trades { get; private set; }

    internal int Bought => Shop == null || List == null ? 0 : List.CountAt(_pos);

    internal bool IsSeen(Level level) => level.GetGameTime() - _seenAt is >= 0 and <= 1;

    internal void Look(LocalPlayer player)
    {
        Shop = null;
        List = ShoppingList.Read(player.GetMainHandItem());
        HitResult hit = Minecraft.GetInstance().HitResult;
        bool isShown = hit?.Type == HitResultType.Block
            ? LookAt(player, hit)
            : List != null && hit?.Entity is { } keeper && StockKeepers.FindTicker(keeper) is { } ticker &&
              player.Level.GetBlockEntity(ticker) is StockNodeBlockEntity node && node.Network == List.Network;
        _seenAt = isShown ? player.Level.GetGameTime() : Unseen;
    }

    internal void Take(BlockPos pos, int trades)
    {
        if (pos == _pos)
            Trades = trades;
    }

    private bool LookAt(LocalPlayer player, HitResult hit)
    {
        BlockPos pos = hit.AsBlockPos;
        if (player.Level.GetBlockEntity(pos) is not TableClothBlockEntity { Shop: { IsOpen: true } shop } ||
            BlockFilters.FindOpened(player, player.Level, InteractionHand.MainHand, hit) != null)
            return false;
        Shop = shop;
        long now = player.Level.GetGameTime();
        if (pos == _pos && now < _askAgainAt && now >= _askAgainAt - AskInterval)
            return true;
        if (pos != _pos)
            Trades = 0;
        _pos = pos;
        _askAgainAt = now + AskInterval;
        player.PacketListener?.Send(ClientPlayNetworking.CreateC2SPacket(ShopPackets.Ask, ShopPackets.WriteAsk(pos)));
        return true;
    }
}
