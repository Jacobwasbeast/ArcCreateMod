using System;
using System.Collections.Generic;
using ArcCreate.Decoration;
using ConsolesForever.Core;

namespace ArcCreate.Stock.Gauges;

internal static class GaugeSlots
{
    internal const int Count = 4;
    internal const float Spacing = 0.5f;
    private const int Across = 2;
    private const float FirstMiddle = 0.25f;
    private const float ItemHeight = 1.5f / 16.0f;
    private const float Thickness = 2.0f / 16.0f;

    private static readonly string[] s_names = { "top_left", "top_right", "bottom_left", "bottom_right" };
    private static readonly BoxSet[] s_boxes = MakeBoxes();
    private static readonly BoxSet[] s_single = MakeSingleBoxes();

    internal static int Keep(int slot) => slot & (Count - 1);

    internal static string NameOf(int slot) => s_names[slot];

    internal static int OffsetX(int slot) => 1 - slot % Across;

    internal static int OffsetZ(int slot) => 1 - slot / Across;

    internal static (float X, float Y, float Z) FindMiddle(GaugeFrame frame, int slot, float height = ItemHeight)
    {
        return frame.Place(FirstMiddle + OffsetX(slot) * Spacing, height, FirstMiddle + OffsetZ(slot) * Spacing);
    }

    internal static int FindNearest(GaugeFrame frame, float x, float y, float z)
    {
        int nearest = 0;
        float best = float.MaxValue;
        for (int slot = 0; slot < Count; slot++)
        {
            (float slotX, float slotY, float slotZ) = FindMiddle(frame, slot, 0.0f);
            float distance = (slotX - x) * (slotX - x) + (slotY - y) * (slotY - y) + (slotZ - z) * (slotZ - z);
            if (distance > best)
                continue;
            best = distance;
            nearest = slot;
        }

        return nearest;
    }

    internal static BoxSet GetBoxes(GaugeFrame frame, int filled) => s_boxes[frame.Index * (1 << Count) + filled];

    internal static AABB GetBox(GaugeFrame frame, int slot) => s_single[frame.Index * Count + slot].Outline;

    private static BoxSet[] MakeBoxes()
    {
        const int kinds = 1 << Count;
        var all = new BoxSet[GaugeFrame.Count * kinds];
        for (int i = 0; i < all.Length; i++)
        {
            GaugeFrame frame = GaugeFrame.At(i / kinds);
            int filled = i % kinds;
            var boxes = new List<AABB>(Count);
            for (int slot = 0; slot < Count; slot++)
                if ((filled & 1 << slot) != 0)
                    boxes.Add(MakeBox(frame, slot));
            if (filled == 0)
                boxes.Add(MakeBox(frame, 0.0f, 0.0f, 1.0f));
            all[i] = new BoxSet(boxes.ToArray());
        }

        return all;
    }

    private static BoxSet[] MakeSingleBoxes()
    {
        var all = new BoxSet[GaugeFrame.Count * Count];
        for (int i = 0; i < all.Length; i++)
            all[i] = new BoxSet(new[] { MakeBox(GaugeFrame.At(i / Count), i % Count) });
        return all;
    }

    private static AABB MakeBox(GaugeFrame frame, int slot)
    {
        return MakeBox(frame, OffsetX(slot) * Spacing, OffsetZ(slot) * Spacing, Spacing);
    }

    private static AABB MakeBox(GaugeFrame frame, float x, float z, float size)
    {
        (float X, float Y, float Z) first = frame.Place(x, 0.0f, z);
        (float X, float Y, float Z) second = frame.Place(x + size, Thickness, z + size);
        return AABB.NewPermanent(Math.Min(first.X, second.X), Math.Min(first.Y, second.Y),
            Math.Min(first.Z, second.Z), Math.Max(first.X, second.X), Math.Max(first.Y, second.Y),
            Math.Max(first.Z, second.Z));
    }
}
