using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Levels;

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
        return (float)(ThreeQuarters + GetAngle(heading));
    }

    internal static double GetAngle(Vector3d heading) => Math.Atan2(heading.Z, heading.X) * RadiansToDegrees;

    internal static double GetClimb(Vector3d heading)
    {
        return Math.Atan2(heading.Y, new Vector3d(heading.X, 0.0, heading.Z).Length) * RadiansToDegrees;
    }

    internal static Vector3d PositionOf(Minecart cart) => new(cart.X, cart.Y, cart.Z);

    internal static BlockPos FindRailPos(Level level, Vector3d position)
    {
        BlockPos pos = position.ToBlockPos();
        return BaseRailBlock.IsRail(level, pos.Below()) ? pos.Below() : pos;
    }

    internal static RailShape FindRail(Minecart cart) => FindRail(cart.Level, PositionOf(cart));

    internal static RailShape FindRail(Level level, Vector3d position)
    {
        BlockState state = level.GetBlockState(FindRailPos(level, position));
        return state.GetBlock() is BaseRailBlock rail ? state.GetValue(rail.GetShapeProperty()) : null;
    }

    internal static Vector3d GetAlong(RailShape shape)
    {
        int[][] exits = Minecart.Exits[shape.Data];
        return new Vector3d(exits[1][0] - exits[0][0], 0.0, exits[1][2] - exits[0][2]).Normalize();
    }
}
