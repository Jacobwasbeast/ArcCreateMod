using ConsolesForever.Nbt;

namespace ArcCreate.Carts.Couplings;

internal sealed class CartLink
{
    private const string CartTag = "Cart";
    private const string LengthTag = "Length";
    private const string ContraptionTag = "Contraption";

    internal CartLink(string cartId, int length, bool isContraption)
    {
        CartId = cartId;
        Length = length;
        IsContraption = isContraption;
    }

    internal string CartId { get; }
    internal int Length { get; }
    internal bool IsContraption { get; }

    internal static CartLink Load(CompoundTag tag)
    {
        return new CartLink(tag.GetString(CartTag), tag.GetInt(LengthTag), tag.GetBoolean(ContraptionTag));
    }

    internal CompoundTag Save()
    {
        var tag = new CompoundTag();
        tag.PutString(CartTag, CartId);
        tag.PutInt(LengthTag, Length);
        tag.PutBoolean(ContraptionTag, IsContraption);
        return tag;
    }
}
