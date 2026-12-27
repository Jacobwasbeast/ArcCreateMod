using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Contraptions.Mounted;
using ArcCreate.Notices;
using ArcCreate.Settings.Server;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;

namespace ArcCreate.Carts.Couplings;

internal static class CartCoupler
{
    internal const int Shortest = 2;
    private const string Messages = "create.minecart_coupling.";
    private const int LongestTrain = 1000;

    internal static bool Couple(Player player, Minecart first, Minecart second, bool isForContraption)
    {
        int length = (int)(CartHeading.PositionOf(first) - CartHeading.PositionOf(second)).Length;
        if (length < Shortest && isForContraption)
            return false;
        length = System.Math.Max(length, Shortest);
        string problem = length > ContraptionSettings.LongestCoupling.Value ? "too_far" : FindProblem(first, second);
        if (problem != null)
        {
            Tell(player, problem);
            return false;
        }

        if (AreCoupled(first, second))
            return false;
        Aim(first, true);
        Aim(second, false);
        CoupledCarts.SetLink(first, true, new CartLink(second.GetUUID(), length, isForContraption));
        CoupledCarts.SetLink(second, false, new CartLink(first.GetUUID(), length, isForContraption));
        return true;
    }

    internal static void Tell(Player player, string message) => PlayerNotice.Tell(player, Messages + message);

    internal static int Decouple(Minecart cart)
    {
        int couplings = 0;
        for (int side = 0; side < 2; side++)
        {
            bool isLeading = side == 0;
            if (CoupledCarts.FindLinks(cart)?.Get(isLeading) is not { } link ||
                CoupledCarts.Find(cart.Level, link.CartId) is not { } other)
                continue;
            Unlink(cart, isLeading);
            Unlink(other, !isLeading);
            if (!link.IsContraption)
                couplings++;
        }

        return couplings;
    }

    internal static void Separate(Minecart cart, Minecart other)
    {
        bool isLeading = CoupledCarts.FindLinks(cart)?.Leading?.CartId == other.GetUUID();
        Unlink(cart, isLeading);
        Unlink(other, !isLeading);
    }

    internal static void Unlink(Minecart cart, bool isLeading)
    {
        if (CoupledCarts.FindLinks(cart)?.Get(isLeading) is not { } link)
            return;
        CoupledCarts.SetLink(cart, isLeading, null);
        if (link.IsContraption && CartContraptionEntity.FindOn(cart) is { } entity && entity.FarCartId == link.CartId)
            entity.Disassemble();
    }

    internal static void Break(Minecart cart)
    {
        CartLinks links = CoupledCarts.FindLinks(cart);
        for (int side = 0; side < 2; side++)
        {
            bool isLeading = side == 0;
            if (links.Get(isLeading) is not { } link || CoupledCarts.Find(cart.Level, link.CartId) is not { } other)
                continue;
            Unlink(other, !isLeading);
            if (link.IsContraption)
                continue;
            Vector3d middle = (CartHeading.PositionOf(cart) + CartHeading.PositionOf(other)) * 0.5;
            var item = new ItemEntity(cart.Level, middle.X, middle.Y, middle.Z,
                new ItemInstance(CreateCouplings.Coupling, 1));
            item.SetDefaultPickUpDelay();
            cart.Level.AddEntity(item);
        }
    }

    private static string FindProblem(Minecart first, Minecart second)
    {
        if (CoupledCarts.FindLinks(first) is { IsFull: true } || CoupledCarts.FindLinks(second) is { IsFull: true })
            return "two_couplings_max";
        if (AreCoupled(first, second))
            return null;
        List<Minecart> train = CollectTrain(first);
        if (train == null || CollectTrain(second) == null)
            return "unloaded";
        return train.Contains(second) ? "no_loops" : null;
    }

    internal static bool AreCoupled(Minecart first, Minecart second)
    {
        return CoupledCarts.FindLinks(first)?.Leading?.CartId == second.GetUUID() ||
               CoupledCarts.FindLinks(second)?.Leading?.CartId == first.GetUUID();
    }

    private static void Aim(Minecart cart, bool isLeading)
    {
        if (CoupledCarts.FindLinks(cart)?.Get(isLeading) == null)
            return;
        foreach (Minecart member in CollectTrain(cart))
            CoupledCarts.FindLinks(member).Flip();
    }

    private static List<Minecart> CollectTrain(Minecart cart)
    {
        var train = new List<Minecart> { cart };
        bool isForward = CoupledCarts.FindLinks(cart)?.Leading != null;
        while (CoupledCarts.FindLinks(train[^1])?.Get(isForward) != null)
        {
            Minecart next = CoupledCarts.FindNext(train[^1], isForward);
            if (next == null || train.Count == LongestTrain)
                return null;
            train.Add(next);
        }

        return train;
    }
}
