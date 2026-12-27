using System;
using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Core;

namespace ArcCreate.Steam.Whistles;

internal static class WhistleShapes
{
    private const double SmallInset = 4.0;
    private const double BodyBottom = 3.0;
    private const double Pixels = 16.0;

    private static readonly BoxShape s_base = new((1.0, 0.0, 1.0, 15.0, 3.0, 15.0), (5.0, 0.0, 5.0, 11.0, 8.0, 11.0));
    private static readonly AABB[] s_bodies = new AABB[WhistleSize.All.Count];
    private static readonly AABB[,] s_outlines = new AABB[WhistleSize.All.Count, Direction.Values.Count];
    private static readonly AABB[,] s_extensions = new AABB[WhistleSize.All.Count, 3];

    static WhistleShapes()
    {
        foreach (WhistleSize size in WhistleSize.All)
        {
            s_bodies[size.Index] = Pole(size, BodyBottom, Pixels);
            foreach (Direction up in Direction.Values)
                if (up != Direction.Down)
                    s_outlines[size.Index, up.Data3D] = Join(s_bodies[size.Index], GetBase(up));
            foreach (ExtensionShape shape in new[]
                         { ExtensionShape.Single, ExtensionShape.Double, ExtensionShape.Connected })
                s_extensions[size.Index, shape.Index] = Pole(size, 0.0, shape.Height);
        }
    }

    internal static AABB GetOutline(WhistleSize size, Direction up) => s_outlines[size.Index, up.Data3D];

    internal static AABB GetExtension(WhistleSize size, ExtensionShape shape) => s_extensions[size.Index, shape.Index];

    internal static void Collide(BlockPos pos, AABB entityBox, List<AABB> found, WhistleSize size, Direction up)
    {
        AABB body = s_bodies[size.Index].Move(pos);
        if (entityBox.Intersects(body))
            found.Add(body);
        s_base.Collide(pos, entityBox, found, up, AxisMath.Across(up.Axis, true));
    }

    private static AABB GetBase(Direction up) => s_base.GetOutline(up, AxisMath.Across(up.Axis, true));

    private static AABB Pole(WhistleSize size, double from, double to)
    {
        double near = (SmallInset - size.Index) / Pixels;
        return AABB.NewPermanent(near, from / Pixels, near, 1.0 - near, to / Pixels, 1.0 - near);
    }

    private static AABB Join(AABB first, AABB second)
    {
        return AABB.NewPermanent(Math.Min(first.MinX, second.MinX), Math.Min(first.MinY, second.MinY),
            Math.Min(first.MinZ, second.MinZ), Math.Max(first.MaxX, second.MaxX), Math.Max(first.MaxY, second.MaxY),
            Math.Max(first.MaxZ, second.MaxZ));
    }
}
