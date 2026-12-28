using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Notices;
using ArcCreate.Packages;
using ArcCreate.Packages.Orders;
using ArcCreate.Settings;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Stock.Requesters;

internal static class RequesterPackets
{
    internal const int Slots = 9;
    internal const int MostItems = 256;

    internal static Identifier Menu { get; } = new(CreateMod.Id, "requester_menu");
    private static Identifier Configure { get; } = new(CreateMod.Id, "requester");

    internal static void Register()
    {
        ServerPlayNetworking.RegisterGlobalReceiver(Configure, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            if (SettingRights.MayChange(player, pos) &&
                player.Level.GetBlockEntity(pos) is RequesterBlockEntity requester &&
                StockNetworks.MayUse(requester.Network, player))
                Take(requester, buffer);
        });
    }

    internal static void Open(Player player, RequesterBlockEntity requester)
    {
        if (!StockNetworks.MayUse(requester.Network, player))
            PlayerNotice.Tell(player, LinkedItem.ProtectedKey);
        else if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, Menu, PacketByteBufs.Create().WriteBlockPos(requester.Pos));
    }

    internal static (Identifier, PacketByteBuf) Write(BlockPos pos, IReadOnlyList<CountedItem> items, string address,
        bool allowsPartial)
    {
        PacketByteBuf buffer = PacketByteBufs.Create().WriteBlockPos(pos).WriteString(address)
            .WriteBoolean(allowsPartial);
        CountedItem.WriteAll(buffer, items);
        return (Configure, buffer);
    }

    private static void Take(RequesterBlockEntity requester, PacketByteBuf buffer)
    {
        string address = buffer.ReadString(PackageAddress.Longest);
        bool allowsPartial = buffer.ReadBoolean();
        List<CountedItem> items = CountedItem.ReadAll(buffer, Slots);
        foreach (CountedItem item in items)
            item.Count = Math.Clamp(item.Count, 1, MostItems);
        var order = new PackageOrder(items, requester.Order.Crafts);
        requester.Configure(order.IsOnlyCrafts() ? order : PackageOrder.OfItems(items), address, allowsPartial);
    }
}
