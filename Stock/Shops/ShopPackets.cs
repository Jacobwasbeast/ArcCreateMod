using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Settings;
using ConsolesForever.Core;

namespace ArcCreate.Stock.Shops;

internal static class ShopPackets
{
    internal static Identifier Ask { get; } = new(CreateMod.Id, "shop_ask");
    internal static Identifier Trades { get; } = new(CreateMod.Id, "shop_trades");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Ask, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            if (!SettingRights.IsNear(player, pos) ||
                player.Level.GetBlockEntity(pos) is not TableClothBlockEntity { Shop: { IsOpen: true } shop })
                return;
            int trades = shop.CountTrades(ShoppingList.Read(player.GetMainHandItem()));
            ServerPlayNetworking.Send(player, Trades,
                PacketByteBufs.Create().WriteBlockPos(pos).WriteVarInt(trades));
        });
    }

    internal static PacketByteBuf WriteAsk(BlockPos pos) => PacketByteBufs.Create().WriteBlockPos(pos);
}
