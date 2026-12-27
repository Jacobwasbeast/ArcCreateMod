using System;
using System.Collections.Generic;
using Arc.Api.Networking;
using Arc.Api.Util;
using ArcCreate.Advancements;
using ArcCreate.Packages;
using ArcCreate.Packages.Orders;
using ArcCreate.Settings;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Requesters;
using ArcCreate.Worlds;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Stock.Tickers;

internal static class TickerPackets
{
    internal const int KindsPerPacket = 100;
    internal const int LongestName = 28;
    private const int FullPacket = 14000;
    private const int MostCategories = TickerBlockEntity.MostCategories + 1;

    internal static Identifier Request { get; } = new(CreateMod.Id, "stock_keeper");
    internal static Identifier Stock { get; } = new(CreateMod.Id, "stock_list");
    internal static Identifier Dismiss { get; } = new(CreateMod.Id, "stock_dismiss");
    internal static Identifier Categories { get; } = new(CreateMod.Id, "stock_categories");
    private static Identifier Refresh { get; } = new(CreateMod.Id, "stock_refresh");
    private static Identifier Order { get; } = new(CreateMod.Id, "stock_order");
    private static Identifier Lock { get; } = new(CreateMod.Id, "stock_lock");
    private static Identifier Hide { get; } = new(CreateMod.Id, "stock_hide");
    private static Identifier Edit { get; } = new(CreateMod.Id, "stock_edit");
    private static Identifier Rename { get; } = new(CreateMod.Id, "stock_rename");

    internal static void Register()
    {
        Listen(Refresh, (player, ticker, buffer) =>
        {
            if (StockKeepers.IsPresent(ticker.Level, ticker.Pos))
                SendStock(player, ticker);
            else
                Send(player, Dismiss, PacketByteBufs.Create().WriteBlockPos(ticker.Pos));
        });
        Listen(Order, TakeOrder);
        Listen(Lock, (player, ticker, buffer) =>
        {
            if (StockNetworks.Find(ticker.Network) is { } network && network.IsOwnedBy(player))
                network.IsLocked = buffer.ReadBoolean();
        });
        Listen(Hide, (player, ticker, buffer) => ticker.Hide(player, ReadIndices(buffer)));
        Listen(Edit, (player, ticker, buffer) =>
            EditCategory(player, ticker, (CategoryEdit)buffer.ReadByte(), buffer.ReadVarInt(), buffer.ReadVarInt()));
        Listen(Rename, (player, ticker, buffer) =>
            ticker.RenameCategory(buffer.ReadVarInt(), buffer.ReadString(LongestName)));
    }

    internal static void OpenRequest(Player player, TickerBlockEntity ticker)
    {
        StockNetwork network = StockNetworks.Find(ticker.Network);
        Send(player, Request, PacketByteBufs.Create().WriteBlockPos(ticker.Pos)
            .WriteBoolean(network?.IsOwnedBy(player) == true).WriteBoolean(network?.IsLocked == true));
    }

    internal static void OpenCategories(Player player, BlockPos pos)
    {
        Send(player, Categories, PacketByteBufs.Create().WriteBlockPos(pos));
    }

    internal static (Identifier, PacketByteBuf) WriteRefresh(BlockPos pos)
    {
        return (Refresh, PacketByteBufs.Create().WriteBlockPos(pos));
    }

    internal static (Identifier, PacketByteBuf) WriteOrder(BlockPos pos, PackageOrder order, string address,
        bool isForItem)
    {
        PacketByteBuf buffer = PacketByteBufs.Create().WriteBlockPos(pos).WriteString(address)
            .WriteBoolean(isForItem);
        order.Write(buffer);
        return (Order, buffer);
    }

    internal static (Identifier, PacketByteBuf) WriteLock(BlockPos pos, bool isLocked)
    {
        return (Lock, PacketByteBufs.Create().WriteBlockPos(pos).WriteBoolean(isLocked));
    }

    internal static (Identifier, PacketByteBuf) WriteHidden(BlockPos pos, int[] categories)
    {
        return (Hide, PacketByteBufs.Create().WriteBlockPos(pos).WriteIntArray(categories));
    }

    internal static (Identifier, PacketByteBuf) WriteEdit(BlockPos pos, CategoryEdit edit, int category, int value)
    {
        return (Edit, PacketByteBufs.Create().WriteBlockPos(pos).WriteByte((int)edit).WriteVarInt(category)
            .WriteVarInt(value));
    }

    internal static (Identifier, PacketByteBuf) WriteName(BlockPos pos, int category, string name)
    {
        return (Rename, PacketByteBufs.Create().WriteBlockPos(pos).WriteVarInt(category).WriteString(name));
    }

    private static void Listen(Identifier channel, Action<ServerPlayer, TickerBlockEntity, PacketByteBuf> handle)
    {
        ServerPlayNetworking.RegisterGlobalReceiver(channel, (server, player, handler, buffer, sender) =>
        {
            BlockPos pos = buffer.ReadBlockPos();
            if (SettingRights.MayChange(player, pos) &&
                player.Level.GetBlockEntity(pos) is TickerBlockEntity ticker &&
                StockNetworks.MayUse(ticker.Network, player))
                handle(player, ticker, buffer);
        });
    }

    private static void Send(Player player, Identifier channel, PacketByteBuf buffer)
    {
        if (player is ServerPlayer { Connection: not null } receiver)
            ServerPlayNetworking.Send(receiver, channel, buffer);
    }

    private static void SendStock(Player player, TickerBlockEntity ticker)
    {
        ItemSummary summary = StockSummaries.GetRecent(ticker.Network);
        IReadOnlyList<CountedItem> items = summary.ByCount;
        int sent = 0;
        do
        {
            bool isFirst = sent == 0;
            PacketByteBuf kinds = PacketByteBufs.Create();
            int count = 0;
            for (; sent < items.Count && count < KindsPerPacket && kinds.WriterIndex() < FullPacket; sent++)
            {
                PacketByteBuf kind = PacketByteBufs.Create();
                items[sent].Write(kind);
                if (kind.WriterIndex() > PacketSize.Largest - FullPacket)
                    continue;
                kinds.WriteBytes(kind.GetWrittenBytes());
                count++;
            }

            Send(player, Stock, PacketByteBufs.Create().WriteBlockPos(ticker.Pos).WriteVarInt(summary.Links)
                .WriteBoolean(isFirst).WriteBoolean(sent == items.Count).WriteVarInt(count)
                .WriteBytes(kinds.GetWrittenBytes()));
        } while (sent < items.Count);
    }

    private static void TakeOrder(ServerPlayer player, TickerBlockEntity ticker, PacketByteBuf buffer)
    {
        string address = buffer.ReadString(PackageAddress.Longest);
        bool isForItem = buffer.ReadBoolean();
        PackageOrder order = PackageOrder.Read(buffer);
        if (isForItem)
        {
            if (!order.IsEmpty)
                ProgrammedOrder.Program(player, ticker, order, address);
            return;
        }

        if (!order.IsEmpty)
        {
            StockSounds.Play(ticker.Level, ticker.Pos, StockSounds.Request);
            ticker.Announce();
            LogisticsAdvancements.StockTicker.AwardTo(player);
        }

        ticker.Order(order, address);
    }

    private static void EditCategory(Player player, TickerBlockEntity ticker, CategoryEdit edit, int category,
        int value)
    {
        switch (edit)
        {
            case CategoryEdit.Put when value >= 0 && value < Inventory.InventorySize:
                ticker.PutCategory(player, category, value);
                break;
            case CategoryEdit.Move:
                ticker.MoveCategory(category, value);
                break;
            case CategoryEdit.Remove:
                ticker.RemoveCategory(player, category);
                break;
        }
    }

    private static int[] ReadIndices(PacketByteBuf buffer)
    {
        int[] indices = buffer.ReadIntArray();
        return indices.Length <= MostCategories ? indices : Array.Empty<int>();
    }
}
