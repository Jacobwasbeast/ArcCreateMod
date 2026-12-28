using ArcCreate.Packages.Orders;
using ConsolesForever.Items;

namespace ArcCreate.Packages.Packagers;

internal sealed class PackagingRequest
{
    internal PackagingRequest(CountedItem item, int count, string address, int link, int orderId, PackageOrder order)
    {
        Item = item;
        Count = count;
        Address = address;
        Link = link;
        OrderId = orderId;
        Order = order;
    }

    internal CountedItem Item { get; }
    internal int Count { get; set; }
    internal string Address { get; }
    internal int Link { get; }
    internal bool IsLastLink { get; set; }
    internal int Packages { get; set; }
    internal int OrderId { get; }
    internal PackageOrder Order { get; }

    internal bool Wants(ItemInstance stack) => Item.Is(stack);

    internal bool ContinuesAs(PackagingRequest next) => Address == next.Address && OrderId == next.OrderId;
}
