using ConsolesForever.Nbt;

namespace ArcCreate.Carts.Couplings;

internal sealed class CartLinks
{
    private const string LeadingTag = "MainCoupling";
    private const string FollowingTag = "ConnectedCoupling";

    internal CartLink Leading { get; private set; }
    internal CartLink Following { get; private set; }
    internal bool IsEmpty => Leading == null && Following == null;
    internal bool IsFull => Leading != null && Following != null;
    internal bool IsOnContraption => Leading is { IsContraption: true } || Following is { IsContraption: true };

    internal static CartLinks Load(CompoundTag tag)
    {
        var links = new CartLinks();
        if (tag.Contains(LeadingTag))
            links.Leading = CartLink.Load(tag.GetCompound(LeadingTag));
        if (tag.Contains(FollowingTag))
            links.Following = CartLink.Load(tag.GetCompound(FollowingTag));
        return links;
    }

    internal void Save(CompoundTag tag)
    {
        if (Leading != null)
            tag.Put(LeadingTag, Leading.Save());
        if (Following != null)
            tag.Put(FollowingTag, Following.Save());
    }

    internal CartLink Get(bool isLeading) => isLeading ? Leading : Following;

    internal void Set(bool isLeading, CartLink link)
    {
        if (isLeading)
            Leading = link;
        else
            Following = link;
    }

    internal void Flip() => (Leading, Following) = (Following, Leading);
}
