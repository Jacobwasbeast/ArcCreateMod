using System;
using ConsolesForever.Core;

namespace ArcCreate.Decoration;

internal sealed class DirectionalBoxes
{
    private const double Middle = 8.0;
    private const double Whole = 16.0;
    private readonly BoxSet[] _sets;

    internal DirectionalBoxes(params (double X0, double Y0, double Z0, double X1, double Y1, double Z1)[] upward)
    {
        _sets = new BoxSet[Direction.Values.Count];
        foreach (Direction facing in Direction.Values)
            _sets[facing.Data3D] = new BoxSet(Array.ConvertAll(upward, box => Turn(box, facing)));
    }

    internal BoxSet Get(Direction facing) => _sets[facing.Data3D];

    private static (double, double, double, double, double, double) Turn(
        (double X0, double Y0, double Z0, double X1, double Y1, double Z1) box, Direction facing)
    {
        (double X, double Y, double Z) first = Turn(box.X0, box.Y0, box.Z0, facing);
        (double X, double Y, double Z) second = Turn(box.X1, box.Y1, box.Z1, facing);
        return (Math.Min(first.X, second.X), Math.Min(first.Y, second.Y), Math.Min(first.Z, second.Z),
            Math.Max(first.X, second.X), Math.Max(first.Y, second.Y), Math.Max(first.Z, second.Z));
    }

    private static (double X, double Y, double Z) Turn(double x, double y, double z, Direction facing)
    {
        if (facing == Direction.UP)
            return (x, y, z);
        if (facing == Direction.Down)
            return (x, Whole - y, Whole - z);
        double across = x - Middle;
        double along = y - Middle;
        double height = Middle - z;
        return (Middle + across * facing.StepZ + along * facing.StepX, Middle + height,
            Middle + along * facing.StepZ - across * facing.StepX);
    }
}
