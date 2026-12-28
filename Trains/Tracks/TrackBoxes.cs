using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Decoration;

namespace ArcCreate.Trains.Tracks;

internal static class TrackBoxes
{
    internal const double HalfWidth = 22.0 / 16.0;
    internal const double HalfHeight = 2.0 / 16.0;

    private const double HalfLength = 0.5;
    private const double LongHalfLength = 11.3 / 16.0;
    private const double PortalOverhang = 0.25;
    private const int Steps = 4;

    private static readonly Dictionary<TrackShape, TiltedBox[]> s_wide = new();
    private static readonly Dictionary<TrackShape, BoxSet> s_aimed = new();
    private static readonly BoxSet s_flat = new((0, 0, 0, 16, 4, 16));

    static TrackBoxes()
    {
        foreach (TrackShape shape in TrackShape.All)
        {
            s_wide.Add(shape, Array.ConvertAll(shape.Axes, axis => MakeWide(shape, axis)));
            s_aimed.Add(shape, shape.IsSlope ? MakeSteps(shape) : s_flat);
        }
    }

    internal static BoxSet Floor { get; } = new((0, 0, 0, 16, 2, 16));

    internal static TiltedBox[] GetWide(TrackShape shape) => s_wide[shape];

    internal static BoxSet GetAimed(TrackShape shape) => s_aimed[shape];

    private static TiltedBox MakeWide(TrackShape shape, Vector3d axis)
    {
        Vector3d along = axis.Normalize();
        var centre = new Vector3d(0.5, shape.CentreHeight, 0.5);
        double halfLength = axis.LengthSquared > 1.0 ? LongHalfLength : HalfLength;
        if (shape.IsPortal)
        {
            centre += along * PortalOverhang;
            halfLength += PortalOverhang;
        }

        return new TiltedBox(centre + shape.Normal * HalfHeight, along, shape.Normal,
            new Vector3d(HalfWidth, HalfHeight, halfLength));
    }

    private static BoxSet MakeSteps(TrackShape shape)
    {
        const double pixels = 16.0;
        const double size = pixels / Steps;
        var steps = new (double, double, double, double, double, double)[Steps];
        for (int i = 0; i < Steps; i++)
        {
            double low = i * size;
            bool rises = shape.Facing.StepX + shape.Facing.StepZ > 0;
            double near = rises ? low : pixels - low - size;
            bool isAlongX = shape.Facing.StepX != 0;
            steps[i] = (isAlongX ? near : 0.0, low, isAlongX ? 0.0 : near, isAlongX ? near + size : pixels, low + size,
                isAlongX ? pixels : near + size);
        }

        return new BoxSet(steps);
    }
}
