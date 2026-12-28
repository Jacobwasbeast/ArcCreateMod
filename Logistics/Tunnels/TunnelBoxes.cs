using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Logistics.Tunnels;

internal static class TunnelBoxes
{
    private const int Sides = 4;

    private static readonly SidedBoxes s_doors = new((2, -5, 0, 14, 10, 2));
    private static readonly AABB[] s_frame =
    {
        SidedBoxes.Make((0, 10, 0, 16, 16, 16)), SidedBoxes.Make((2, -5, 2, 14, 10, 14)),
        SidedBoxes.Make((0, -5, 0, 2, 10, 2)), SidedBoxes.Make((14, -5, 0, 16, 10, 2)),
        SidedBoxes.Make((0, -5, 14, 2, 10, 16)), SidedBoxes.Make((14, -5, 14, 16, 10, 16))
    };
    private static readonly AABB[][] s_boxes = MakeAll();

    internal static AABB Outline { get; } = SidedBoxes.Make((0, -5, 0, 16, 16, 16));

    internal static AABB[] Get(int openSides) => s_boxes[openSides];

    private static AABB[][] MakeAll()
    {
        var all = new AABB[1 << Sides][];
        for (int open = 0; open < all.Length; open++)
        {
            var boxes = new List<AABB>(s_frame);
            foreach (Direction side in DirectionPlane.Horizontal.Iterator())
                if ((open & 1 << side.Data2D) == 0)
                    boxes.AddRange(s_doors.Get(side));
            all[open] = boxes.ToArray();
        }

        return all;
    }
}
