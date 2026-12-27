using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Util.Math;

namespace ArcCreate.Carts;

internal static class CartHeading
{
    private const double ThreeQuarters = 270.0;
    private const double RadiansToDegrees = 180.0 / Math.PI;

    internal static Vector3d Find(Minecart cart)
    {
        Vector3d motion = new Vector3d(cart.Xd, 0.0, cart.Zd).Normalize();
        if (FindRail(cart) is not { } shape)
            return motion;
        Vector3d along = GetAlong(shape);
        return along * motion.Dot(along);
    }

    internal static Vector3d GetMoved(Minecart cart) => new(cart.X - cart.Xo, 0.0, cart.Z - cart.Zo);

    internal static float GetYaw(Vector3d heading)
    {
        return (float)(ThreeQuarters + Math.Atan2(heading.Z, heading.X) * RadiansToDegrees);
    }

    internal static BlockPos FindRailPos(Minecart cart)
    {
        var pos = new BlockPos(Mth.Floor(cart.X), Mth.Floor(cart.Y), Mth.Floor(cart.Z));
        return BaseRailBlock.IsRail(cart.Level, pos.Below()) ? pos.Below() : pos;
    }

    internal static RailShape FindRail(Minecart cart)
    {
        BlockState state = cart.Level.GetBlockState(FindRailPos(cart));
        return state.GetBlock() is BaseRailBlock rail ? state.GetValue(rail.GetShapeProperty()) : null;
    }

    internal static Vector3d GetAlong(RailShape shape)
    {
        int[][] exits = Minecart.Exits[shape.Data];
        return new Vector3d(exits[1][0] - exits[0][0], 0.0, exits[1][2] - exits[0][2]).Normalize();
    }
}
