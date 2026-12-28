using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Orders;

internal sealed record PackageFragment(int OrderId, int Link, bool IsLastLink, int Index, bool IsLast,
    PackageOrder Order)
{
    private const string FragmentTag = "OrderData";
    private const string OrderIdTag = "OrderId";
    private const string LinkTag = "LinkIndex";
    private const string LastLinkTag = "IsFinalLink";
    private const string IndexTag = "Index";
    private const string LastTag = "IsFinal";
    private const string OrderTag = "OrderContext";

    internal static PackageFragment Of(ItemInstance box)
    {
        if (box.Tag?.Contains(FragmentTag) != true)
            return null;
        CompoundTag tag = box.Tag.GetCompound(FragmentTag);
        return new PackageFragment(tag.GetInt(OrderIdTag), tag.GetInt(LinkTag), tag.GetBoolean(LastLinkTag),
            tag.GetInt(IndexTag), tag.GetBoolean(LastTag), FindOrder(box));
    }

    internal static PackageOrder FindOrder(ItemInstance box)
    {
        return box.Tag?.Contains(OrderTag) == true ? PackageOrder.Load(box.Tag.GetCompound(OrderTag)) : null;
    }

    internal static void WriteOrder(ItemInstance box, PackageOrder order)
    {
        CompoundTag tag = box.Tag ?? new CompoundTag();
        tag.Put(OrderTag, order.Save());
        box.SetTag(tag);
    }

    internal static bool HaveSameBoxes(ItemInstance first, ItemInstance second)
    {
        return PackageItem.IsPackage(first) && PackageItem.IsPackage(second) && Strip(first).Equals(Strip(second));
    }

    internal void Write(ItemInstance box)
    {
        var data = new CompoundTag();
        data.PutInt(OrderIdTag, OrderId);
        data.PutInt(LinkTag, Link);
        data.PutBoolean(LastLinkTag, IsLastLink);
        data.PutInt(IndexTag, Index);
        data.PutBoolean(LastTag, IsLast);
        CompoundTag tag = box.Tag ?? new CompoundTag();
        tag.Put(FragmentTag, data);
        if (Order != null)
            tag.Put(OrderTag, Order.Save());
        box.SetTag(tag);
    }

    private static CompoundTag Strip(ItemInstance box)
    {
        CompoundTag tag = box.Tag?.Copy() ?? new CompoundTag();
        tag.Remove(FragmentTag);
        tag.Remove(OrderTag);
        return tag;
    }
}
