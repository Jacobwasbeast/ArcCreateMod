using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Tracks;

public sealed class TrackShape : IStringRepresentable
{
    private static readonly Vector3d s_up = new(0.0, 1.0, 0.0);
    private static readonly Vector3d s_alongX = new(1.0, 0.0, 0.0);
    private static readonly Vector3d s_alongZ = new(0.0, 0.0, 1.0);
    private static readonly Vector3d s_diagonal = new(1.0, 0.0, 1.0);
    private static readonly Vector3d s_opposite = new(-1.0, 0.0, 1.0);

    private readonly string _name;

    private TrackShape(string name, params Vector3d[] axes)
    {
        _name = name;
        Axes = axes;
    }

    internal static TrackShape AlongX { get; } = new("xo", s_alongX);
    internal static TrackShape AlongZ { get; } = new("zo", s_alongZ);
    internal static TrackShape Diagonal { get; } = new("pd", s_diagonal);
    internal static TrackShape Opposite { get; } = new("nd", s_opposite);

    internal static IReadOnlyList<TrackShape> Level { get; } = new[] { AlongX, AlongZ, Diagonal, Opposite };

    internal static IReadOnlyList<TrackShape> All { get; } = new[]
    {
        AlongX, AlongZ, Diagonal, Opposite, Rise("an", Direction.North), Rise("as", Direction.South),
        Rise("ae", Direction.East), Rise("aw", Direction.West), Portal("tn", Direction.North),
        Portal("ts", Direction.South), Portal("te", Direction.East), Portal("tw", Direction.West),
        new TrackShape("cr_o", s_alongZ, s_alongX), new TrackShape("cr_d", s_diagonal, s_opposite),
        new TrackShape("cr_pdx", s_alongX, s_diagonal), new TrackShape("cr_pdz", s_alongZ, s_diagonal),
        new TrackShape("cr_ndx", s_alongX, s_opposite), new TrackShape("cr_ndz", s_alongZ, s_opposite)
    };

    internal Vector3d[] Axes { get; }
    internal Vector3d Normal { get; private init; } = s_up;
    internal Direction Facing { get; private init; }
    internal bool IsPortal { get; private init; }
    internal bool IsSlope => Axes[0].Y != 0.0;
    internal bool IsJunction => Axes.Length > 1;
    internal double CentreHeight => IsSlope ? 0.5 : 0.0;

    public string GetSerializedName() => _name;

    public override string ToString() => _name;

    internal static TrackShape Rising(Direction facing) => FindFacing(facing, false);

    internal static TrackShape IntoPortal(Direction facing) => FindFacing(facing, true);

    internal static TrackShape Cross(TrackShape first, TrackShape second)
    {
        foreach (TrackShape shape in All)
            if (shape.IsJunction && (shape.Axes[0] == first.Axes[0] && shape.Axes[1] == second.Axes[0] ||
                                     shape.Axes[0] == second.Axes[0] && shape.Axes[1] == first.Axes[0]))
                return shape;
        return null;
    }

    internal TrackShape WithoutPortal()
    {
        if (!IsPortal)
            return this;
        return Facing.Axis == DirectionAxis.X ? AlongX : AlongZ;
    }

    internal TrackShape Rotate(Rotation rotation)
    {
        return Turn(Vector3d.StepOf(rotation.Rotate(Direction.East)),
            Vector3d.StepOf(rotation.Rotate(Direction.South)));
    }

    internal TrackShape Mirror(Mirror mirror)
    {
        return Turn(Vector3d.StepOf(mirror.Apply(Direction.East)),
            Vector3d.StepOf(mirror.Apply(Direction.South)));
    }

    private static TrackShape Rise(string name, Direction facing)
    {
        Vector3d level = Vector3d.StepOf(facing);
        return new TrackShape(name, level + s_up) { Normal = (s_up - level).Normalize(), Facing = facing };
    }

    private static TrackShape Portal(string name, Direction facing)
    {
        return new TrackShape(name, Vector3d.StepOf(facing)) { Facing = facing, IsPortal = true };
    }

    private static TrackShape FindFacing(Direction facing, bool isPortal)
    {
        foreach (TrackShape shape in All)
            if (shape.Facing == facing && shape.IsPortal == isPortal)
                return shape;
        throw new ArgumentException(facing.Name, nameof(facing));
    }

    private TrackShape Turn(Vector3d east, Vector3d south)
    {
        foreach (TrackShape shape in All)
            if (shape.IsPortal == IsPortal && shape.Axes.Length == Axes.Length && IsTurned(shape, east, south))
                return shape;
        return this;
    }

    private bool IsTurned(TrackShape shape, Vector3d east, Vector3d south)
    {
        foreach (Vector3d axis in Axes)
        {
            Vector3d turned = east * axis.X + south * axis.Z + s_up * axis.Y;
            if (!Array.Exists(shape.Axes, other => other == turned || !IsPortal && other == turned * -1.0))
                return false;
        }

        return true;
    }
}
