using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Util.Math;

namespace ArcCreate.Carts.Couplings;

internal static class CartShift
{
    private const double SlopePull = 0.0078125;
    private const double PassengerShare = 0.75;

    internal static void AlongTrack(Minecart cart, Vector3d shift, BlockPos rail, RailShape shape)
    {
        if (shift == Vector3d.Zero)
            return;
        (double motionX, double motionY, double motionZ) = (cart.Xd, cart.Yd, cart.Zd);
        cart.FallDistance = 0.0f;
        int[] start = Minecart.Exits[shape.Data][0];
        int[] end = Minecart.Exits[shape.Data][1];
        shift += new Vector3d(end[0] - start[0], 0.0, end[2] - start[2]) * ((start[1] - end[1]) * SlopePull / 2.0);
        PlaceOnTrack(cart, rail, start, end, shape.IsAscending() ? rail.Y + 1 : rail.Y);
        double most = cart.GetMaxSpeed();
        double share = cart.IsVehicle() ? PassengerShare : 1.0;
        cart.Move(MoverType.Self, Math.Clamp(share * shift.X, -most, most), 0.0,
            Math.Clamp(share * shift.Z, -most, most), false);
        if (HasLeftThrough(cart, rail, start))
            cart.SetPos(cart.X, cart.Y + start[1], cart.Z);
        else if (HasLeftThrough(cart, rail, end))
            cart.SetPos(cart.X, cart.Y + end[1], cart.Z);
        if (cart.GetPos(cart.X, cart.Y, cart.Z) is { } track)
            cart.SetPos(cart.X, track.Y, cart.Z);
        (cart.Xd, cart.Yd, cart.Zd) = (motionX, motionY, motionZ);
    }

    private static void PlaceOnTrack(Minecart cart, BlockPos rail, int[] start, int[] end, double y)
    {
        double startX = rail.X + 0.5 + start[0] * 0.5;
        double startZ = rail.Z + 0.5 + start[2] * 0.5;
        double alongX = (end[0] - start[0]) * 0.5;
        double alongZ = (end[2] - start[2]) * 0.5;
        double progress;
        if (alongX == 0.0)
            progress = cart.Z - rail.Z;
        else if (alongZ == 0.0)
            progress = cart.X - rail.X;
        else
            progress = ((cart.X - startX) * alongX + (cart.Z - startZ) * alongZ) * 2.0;
        cart.SetPos(startX + alongX * progress, y, startZ + alongZ * progress);
    }

    private static bool HasLeftThrough(Minecart cart, BlockPos rail, int[] exit)
    {
        return exit[1] != 0 && Mth.Floor(cart.X) - rail.X == exit[0] && Mth.Floor(cart.Z) - rail.Z == exit[2];
    }
}
