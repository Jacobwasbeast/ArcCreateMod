using System.Collections.Generic;
using ArcCreate.Decoration.Cloths;
using ArcCreate.Notices;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Networks;
using ArcCreate.Stock.Tickers;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Nbt;
using ConsolesForever.Packs;
using ConsolesForever.Util.Text;

namespace ArcCreate.Stock.Requesters;

internal sealed record ProgrammedOrder(PackageOrder Order, string Address, LinkPlace Ticker, bool IsConnected)
{
    private const string Tag = "AutoRequestData";
    private const string OrderTag = "encoded_request";
    private const string AddressTag = "encoded_target_address";
    private const string TickerTag = "target_offset";
    private const string DimensionTag = "target_dim";
    private const string ConnectedTag = "is_valid";
    private const string KeyPrefix = "create.redstone_requester.";
    private const double Reach = 128.0;

    internal static ProgrammedOrder Empty { get; } = new(PackageOrder.Empty, "", default, false);

    internal static bool CanProgram(ItemInstance stack)
    {
        return stack.GetItem() is RequesterItem or BlockItem { Block: TableClothBlock };
    }

    internal static void Program(Player player, TickerBlockEntity ticker, PackageOrder order, string address)
    {
        ItemInstance held = player.GetMainHandItem();
        if (!CanProgram(held))
            return;
        StockSounds.Confirm(ticker.Level, ticker.Pos);
        var programmed = new ProgrammedOrder(order, address, LinkPlace.Of(ticker), false);
        programmed.Write(held);
        if (held.GetItem() is RequesterItem)
            NetworkTag.Write(held, ticker.Network);
    }

    internal static ProgrammedOrder Read(ItemInstance stack)
    {
        return stack.GetTagElement(Tag) is CompoundTag tag ? Load(tag) : null;
    }

    internal void Write(ItemInstance stack) => stack.AddTagElement(Tag, Save());

    internal static void Clear(ItemInstance stack)
    {
        if (stack.GetTagElement(Tag) == null)
            return;
        CompoundTag tag = stack.Tag.Copy();
        tag.Remove(Tag);
        stack.SetTag(tag.IsEmpty() ? null : tag);
    }

    internal static void AppendTo(List<HtmlString> lines, ItemInstance stack)
    {
        if (Read(stack) is not { } programmed)
            return;
        foreach (CountedItem item in programmed.Order.Stacks)
            lines.Add(new HtmlString(item.Stack.GetHoverName() + " x" + item.Count, MinecraftColour.HTMLColor7, false,
                false, 0));
    }

    internal static ProgrammedOrder Load(CompoundTag tag)
    {
        return new ProgrammedOrder(PackageOrder.Load(tag.GetCompound(OrderTag)), tag.GetString(AddressTag),
            new LinkPlace(tag.GetInt(DimensionTag), BlockPos.DecompressBlockPos(tag.GetLong(TickerTag))),
            tag.GetBoolean(ConnectedTag));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.Put(OrderTag, Order.Save());
        tag.PutString(AddressTag, Address);
        tag.PutLong(TickerTag, Ticker.Pos.CompressBlockPos());
        tag.PutInt(DimensionTag, Ticker.Dimension);
        tag.PutBoolean(ConnectedTag, IsConnected);
        return tag;
    }

    internal ProgrammedOrder Place(BlockEntity entity, Player player)
    {
        LinkPlace own = LinkPlace.Of(entity);
        bool isConnected = own.Dimension == Ticker.Dimension &&
                           Ticker.Pos.DistSqr(own.Pos.X, own.Pos.Y, own.Pos.Z) < Reach * Reach;
        PlayerNotice.Tell(player, KeyPrefix + (isConnected ? "keeper_connected" : "keeper_too_far_away"));
        return this with { IsConnected = isConnected };
    }
}
