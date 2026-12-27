using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;

namespace ArcCreate.Carts.Couplings;

internal static class CouplingPhysics
{
    private const double FastestCart = 1.2;
    private const double FastestCorrection = 1.2;
    private const double LongestStep = 1.0;
    private const double MovesPerTick = 2.0;
    private const double Slack = 1.0 / 8.0;
    private const double OffTrackSlowdown = 0.95;
    private const double Tolerance = 1.0E-5;
    private const int HardSteps = 3;

    internal static void Tick(Minecart leading, Minecart following, double length)
    {
        Steer(leading, following, length);
        Correct(leading, following, length);
    }

    private static void Steer(Minecart leading, Minecart following, double length)
    {
        Vector3d leadingNext = PredictNext(leading);
        Vector3d followingNext = PredictNext(following);
        double stress = length - (leadingNext - followingNext).Length;
        if (Math.Abs(stress) < Tolerance)
            return;
        bool canLeadingYield = CanYield(leading);
        bool canFollowingYield = CanYield(following);
        double share = canLeadingYield != canFollowingYield ? -stress : -stress / 2.0;
        Vector3d leadingMotion = Steer(leading, leadingNext, followingNext, canLeadingYield ? share : 0.0);
        Vector3d followingMotion = Steer(following, followingNext, leadingNext, canFollowingYield ? share : 0.0);
        SetMotion(leading, leadingMotion);
        SetMotion(following, followingMotion);
    }

    private static Vector3d Steer(Minecart cart, Vector3d next, Vector3d otherNext, double amount)
    {
        Vector3d motion = Clamp(MotionOf(cart), LongestStep);
        if (amount == 0.0)
            return motion;
        Vector3d correction = FindCorrection(CartHeading.FindRail(cart.Level, next), next, otherNext, amount);
        return Clamp(motion + Clamp(correction, FastestCart) * (1.0 / MovesPerTick), FastestCart);
    }

    private static Vector3d PredictNext(Minecart cart)
    {
        return CartHeading.PositionOf(cart) + Clamp(MotionOf(cart) * MovesPerTick, LongestStep);
    }

    private static void Correct(Minecart leading, Minecart following, double length)
    {
        if (!CanYield(following) && CanYield(leading))
            (leading, following) = (following, leading);
        bool isFirst = true;
        for (int step = 0; step < HardSteps; step++)
        {
            Minecart cart = step % 2 == 0 ? leading : following;
            Minecart other = step % 2 == 0 ? following : leading;
            Vector3d position = CartHeading.PositionOf(cart);
            Vector3d otherPosition = CartHeading.PositionOf(other);
            double stress = length - (position - otherPosition).Length;
            if (Math.Abs(stress) < Slack)
                continue;
            double amount = isFirst ? -stress / 2.0 : -stress;
            if (!CanYield(cart))
                amount /= 2.0;
            isFirst = false;
            RailShape shape = CartHeading.FindRail(cart.Level, position);
            Vector3d correction = Clamp(FindCorrection(shape, position, otherPosition, amount), FastestCorrection);
            if (shape != null)
            {
                CartShift.AlongTrack(cart, correction, CartHeading.FindRailPos(cart.Level, position), shape);
                continue;
            }

            cart.Move(MoverType.Self, correction.X, correction.Y, correction.Z, false);
            SetMotion(cart, MotionOf(cart) * OffTrackSlowdown);
        }
    }

    private static Vector3d FindCorrection(RailShape shape, Vector3d position, Vector3d other, double amount)
    {
        Vector3d link = other - position;
        return shape == null
            ? link.Normalize() * amount
            : FollowRail(link, amount, CartHeading.GetAlong(shape));
    }

    private static Vector3d FollowRail(Vector3d link, double amount, Vector3d along)
    {
        double towards = along.Dot(link);
        if (towards == 0.0 || amount == 0.0)
            return Vector3d.Zero;
        Vector3d axis = along * -Math.Sign(towards);
        double radius = link.Length - amount;
        double onAxis = -axis.Dot(link);
        double root = onAxis * onAxis - (link.LengthSquared - radius * radius);
        return root < 0.0 ? axis * axis.Dot(link) : axis * (Math.Sqrt(root) - onAxis);
    }

    private static bool CanYield(Minecart cart)
    {
        if (cart is MinecartFurnace furnace)
            return Math.Abs(furnace.PushX) < Tolerance && Math.Abs(furnace.PushZ) < Tolerance;
        return CartHolds.Find(cart) == null;
    }

    private static Vector3d MotionOf(Minecart cart) => new(cart.Xd, cart.Yd, cart.Zd);

    private static void SetMotion(Minecart cart, Vector3d motion)
    {
        cart.Xd = motion.X;
        cart.Yd = motion.Y;
        cart.Zd = motion.Z;
    }

    private static Vector3d Clamp(Vector3d motion, double most)
    {
        return motion.LengthSquared > most * most ? motion.Normalize() * most : motion;
    }
}
