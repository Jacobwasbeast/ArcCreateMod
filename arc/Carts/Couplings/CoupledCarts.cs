using System.Collections.Generic;
using Arc.Api.Attachments;
using Arc.Api.Entity.Event;
using Arc.Api.Event.Lifecycle;
using Arc.Api.Util;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;

namespace ArcCreate.Carts.Couplings;

internal static class CoupledCarts
{
    private static readonly Dictionary<Level, List<Minecart>> s_loaded = new();
    private static AttachmentType<CartLinks> s_links;

    internal static void Register()
    {
        s_links = AttachmentRegistry.Create<CartLinks>(new Identifier(CreateMod.Id, "cart_links"))
            .Persistent((tag, links) => links.Save(tag), CartLinks.Load).Register();
        ServerEntityEvents.EntityLoad.Register((entity, level) =>
        {
            if (entity is Minecart cart && FindLinks(cart) != null)
                Track(cart);
        });
        ServerEntityEvents.EntityUnload.Register((entity, level) => Forget(entity));
        ServerEntityWorldChangeEvents.AfterEntityChangeWorld.Register((original, copy, from, to) =>
        {
            if (copy is not Minecart cart || FindLinks(cart) == null)
                return;
            cart.Attachments().Remove(s_links);
            Untrack(cart);
        });
        ServerTickEvents.EndWorldTick.Register(Tick);
        ServerWorldEvents.Unload.Register((server, level) => s_loaded.Remove(level));
    }

    internal static Minecart Find(Level level, string id) => level.GetEntityByUUID(id) as Minecart;

    internal static CartLinks FindLinks(Minecart cart) => cart.Attachments().Get(s_links);

    internal static Minecart FindNext(Minecart cart, bool isLeading)
    {
        return FindLinks(cart)?.Get(isLeading) is { } link ? Find(cart.Level, link.CartId) : null;
    }

    internal static void SetLink(Minecart cart, bool isLeading, CartLink link)
    {
        CartLinks links = FindLinks(cart);
        if (links == null)
        {
            links = new CartLinks();
            cart.Attachments().Set(s_links, links);
            Track(cart);
        }

        links.Set(isLeading, link);
        if (!links.IsEmpty)
            return;
        cart.Attachments().Remove(s_links);
        CartHolds.SetWaiting(cart, false);
        CartPartner.Show(cart, null);
        Untrack(cart);
    }

    private static void Track(Minecart cart)
    {
        if (!s_loaded.TryGetValue(cart.Level, out List<Minecart> carts))
        {
            carts = new List<Minecart>();
            s_loaded.Add(cart.Level, carts);
        }

        if (!carts.Contains(cart))
            carts.Add(cart);
    }

    private static void Forget(Entity entity)
    {
        if (entity is not Minecart cart || FindLinks(cart) == null)
            return;
        Untrack(cart);
        if (cart.Removed)
            CartCoupler.Break(cart);
    }

    private static void Untrack(Minecart cart)
    {
        if (s_loaded.TryGetValue(cart.Level, out List<Minecart> carts))
            carts.Remove(cart);
    }

    private static void Tick(Level level)
    {
        if (!s_loaded.TryGetValue(level, out List<Minecart> carts))
            return;
        for (int i = carts.Count - 1; i >= 0; i--)
        {
            Minecart cart = carts[i];
            CartLinks links = FindLinks(cart);
            CartHolds.SetWaiting(cart, IsHeldUp(cart, links.Leading) || IsHeldUp(cart, links.Following));
            Minecart next = FindNext(cart, true);
            CartPartner.Show(cart, links.Leading is { IsContraption: false } ? next : null);
            if (next != null)
                CouplingPhysics.Tick(cart, next, links.Leading.Length);
        }
    }

    private static bool IsHeldUp(Minecart cart, CartLink link)
    {
        if (link == null)
            return false;
        Minecart other = Find(cart.Level, link.CartId);
        return other == null || CartHolds.Find(other) is { IsStalled: true };
    }
}
