using Arc.Api.Attachments;
using Arc.Api.Util;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Carts;

internal static class CartHolds
{
    private static AttachmentType<CartHold> s_type;

    internal static void Register()
    {
        s_type = AttachmentRegistry.Create<CartHold>(new Identifier(CreateMod.Id, "cart_hold"))
            .Persistent((tag, hold) => hold.Save(tag), CartHold.Load).Register();
    }

    internal static CartHold Find(Minecart cart) => cart.Attachments().Get(s_type);

    internal static void SetStalled(Minecart cart, bool isStalled)
    {
        CartHold hold = Find(cart);
        if ((hold?.IsStalled ?? false) == isStalled)
            return;
        hold = Start(cart, hold);
        hold.IsStalled = isStalled;
        ReleaseFree(cart, hold);
    }

    internal static void SetWaiting(Minecart cart, bool isWaiting)
    {
        CartHold hold = Find(cart);
        if ((hold?.IsWaiting ?? false) == isWaiting)
            return;
        hold = Start(cart, hold);
        hold.IsWaiting = isWaiting;
        ReleaseFree(cart, hold);
    }

    private static CartHold Start(Minecart cart, CartHold hold)
    {
        if (hold != null)
            return hold;
        hold = new CartHold(cart);
        cart.Attachments().Set(s_type, hold);
        hold.Keep(cart);
        return hold;
    }

    private static void ReleaseFree(Minecart cart, CartHold hold)
    {
        if (hold.IsStalled || hold.IsWaiting)
            return;
        hold.Release(cart);
        cart.Attachments().Remove(s_type);
    }
}
