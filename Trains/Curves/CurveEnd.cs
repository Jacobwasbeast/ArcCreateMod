using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Curves;

internal readonly record struct CurveEnd(BlockPos Block, Vector3d Start, Vector3d Axis, Vector3d Normal, int Lift = 0)
{
    private const double Tolerance = 1.0E-6;

    internal CurveEnd Move(BlockPos offset)
    {
        return this with { Block = Block + offset, Start = Start + Vector3d.CornerOf(offset) };
    }

    internal bool Matches(CurveEnd other)
    {
        return Block == other.Block && IsClose(Start, other.Start) && IsClose(Axis, other.Axis) &&
               IsClose(Normal, other.Normal);
    }

    private static bool IsClose(Vector3d first, Vector3d second)
    {
        return (first - second).LengthSquared < Tolerance * Tolerance;
    }
}
