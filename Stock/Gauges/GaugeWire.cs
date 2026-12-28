using System;
using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Nbt;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeWire
{
    internal const int Bends = 4;
    private const int AnyBend = -1;
    private const string AmountTag = "Amount";
    private const string BendTag = "Bend";
    private const int CompoundTagType = 10;

    private int _bend = AnyBend;
    private List<Direction> _path;

    internal GaugeWire(GaugePlace from)
    {
        From = from;
    }

    internal GaugePlace From { get; set; }
    internal int Amount { get; set; } = 1;
    internal bool IsFailing { get; set; }
    internal int NextBend => (_bend + 1) % Bends;

    internal static GaugeWire Find(List<GaugeWire> wires, GaugePlace from)
    {
        foreach (GaugeWire wire in wires)
            if (wire.From == from)
                return wire;
        return null;
    }

    internal static GaugeWire Find(List<GaugeWire> wires, BlockPos from)
    {
        foreach (GaugeWire wire in wires)
            if (wire.From.Pos == from)
                return wire;
        return null;
    }

    internal static void LoadAll(CompoundTag tag, string name, List<GaugeWire> wires)
    {
        GaugeWire[] known = wires.ToArray();
        wires.Clear();
        ListTag list = tag.GetList(name, CompoundTagType);
        for (int i = 0; i < list.Size(); i++)
        {
            CompoundTag entry = list.GetCompound(i);
            GaugePlace from = GaugePlace.Load(entry);
            GaugeWire wire = Array.Find(known, old => old.From == from) ?? new GaugeWire(from);
            wire.Amount = entry.GetInt(AmountTag);
            wire.Bend(entry.GetInt(BendTag));
            wires.Add(wire);
        }
    }

    internal static ListTag SaveAll(List<GaugeWire> wires)
    {
        var list = new ListTag();
        foreach (GaugeWire wire in wires)
        {
            CompoundTag entry = wire.From.Save(new CompoundTag());
            entry.PutInt(AmountTag, wire.Amount);
            entry.PutInt(BendTag, wire._bend);
            list.Add(entry);
        }

        return list;
    }

    internal void Bend(int bend)
    {
        _bend = bend;
        _path = null;
    }

    internal List<Direction> GetPath(Level level, GaugeFrame frame, GaugePlace to)
    {
        return _path ??= new GaugePath(level, frame, From, to).Find(_bend == AnyBend ? null : _bend);
    }
}
