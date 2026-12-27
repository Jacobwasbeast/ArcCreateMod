using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Gauges;

internal static class GaugeConnections
{
    internal static void Connect(GaugePanel panel, GaugePanel source)
    {
        source.Targets.Add(panel.Place);
        panel.Inputs.Add(new GaugeWire(source.Place));
        source.Gauge.MarkChanged();
        panel.Gauge.MarkChanged();
    }

    internal static void Connect(GaugePanel panel, IGaugeLink link, GaugePlace from)
    {
        if (GaugeWire.Find(panel.Links, from.Pos) is { } known)
            panel.Links.Remove(known);
        panel.Links.Add(new GaugeWire(from));
        link.Gauges.Add(panel.Place);
        panel.Gauge.MarkChanged();
    }

    internal static void Disconnect(GaugePanel panel, GaugePlace source)
    {
        if (GaugeWire.Find(panel.Inputs, source) is not { } wire)
            return;
        panel.Inputs.Remove(wire);
        panel.Gauge.MarkChanged();
        if (GaugePanel.Find(panel.Level, source) is not { } from)
            return;
        from.Targets.Remove(panel.Place);
        from.Gauge.MarkChanged();
    }

    internal static void DisconnectLinks(GaugePanel panel)
    {
        foreach (GaugeWire wire in panel.Links)
            GaugeLinks.Find(panel.Level, wire.From.Pos)?.Gauges.Remove(panel.Place);
        panel.Links.Clear();
        panel.Gauge.MarkChanged();
    }

    internal static void DisconnectAll(GaugePanel panel)
    {
        DisconnectLinks(panel);
        for (int i = panel.Inputs.Count - 1; i >= 0; i--)
            Disconnect(panel, panel.Inputs[i].From);
        for (int i = panel.Targets.Count - 1; i >= 0; i--)
            if (GaugePanel.Find(panel.Level, panel.Targets[i]) is { } target)
                Disconnect(target, panel.Place);
        panel.Targets.Clear();
    }

    internal static void NotifyLinks(GaugePanel panel)
    {
        foreach (GaugeWire wire in panel.Links)
            if (GaugeLinks.Find(panel.Level, wire.From.Pos) is { FeedsGauges: false } link)
                link.OnGaugesChanged();
    }

    internal static bool CycleBends(GaugePanel panel, out int bend)
    {
        bend = 0;
        bool isKnown = false;
        foreach (GaugePlace place in panel.Targets)
        {
            if (GaugePanel.Find(panel.Level, place) is not { } target ||
                GaugeWire.Find(target.Inputs, panel.Place) is not { } wire)
                continue;
            if (!isKnown)
                bend = wire.NextBend;
            isKnown = true;
            wire.Bend(bend);
            target.Gauge.MarkChanged();
        }

        foreach (GaugeWire wire in panel.Links)
        {
            if (!isKnown)
                bend = wire.NextBend;
            isKnown = true;
            wire.Bend(bend);
            panel.Gauge.MarkChanged();
        }

        return isKnown;
    }

    internal static bool Move(GaugePanel panel, GaugePlace to)
    {
        Level level = panel.Level;
        FactoryGaugeBlockEntity from = panel.Gauge;
        BlockState state = level.GetBlockState(from.Pos);
        BlockState existing = level.GetBlockState(to.Pos);
        bool isShared = existing.GetBlock() is FactoryGaugeBlock;
        if (GaugePanel.Find(level, to) != null || !GaugeRules.IsInReach(panel, to.Pos) ||
            (isShared ? existing != state : existing.GetMaterial() != Material.Air))
            return false;
        if (!isShared)
            level.SetBlock(to.Pos, state, Block.UpdateAll, false);
        if (level.GetBlockEntity(to.Pos) is not FactoryGaugeBlockEntity gauge)
            return false;
        GaugePlace old = panel.Place;
        from.Take(panel.Slot);
        panel.MoveTo(gauge, to.Slot);
        gauge.Put(panel);
        Readdress(panel, old);
        gauge.MarkChanged();
        from.MarkChanged();
        return true;
    }

    private static void Readdress(GaugePanel panel, GaugePlace old)
    {
        foreach (GaugePlace place in panel.Targets)
        {
            if (GaugePanel.Find(panel.Level, place) is not { } target ||
                GaugeWire.Find(target.Inputs, old) is not { } wire)
                continue;
            wire.From = panel.Place;
            target.Gauge.MarkChanged();
        }

        foreach (GaugeWire wire in panel.Inputs)
        {
            if (GaugePanel.Find(panel.Level, wire.From) is not { } source)
                continue;
            source.Targets.Remove(old);
            source.Targets.Add(panel.Place);
            source.Gauge.MarkChanged();
        }

        foreach (GaugeWire wire in panel.Links)
        {
            if (GaugeLinks.Find(panel.Level, wire.From.Pos) is not { } link)
                continue;
            link.Gauges.Remove(old);
            link.Gauges.Add(panel.Place);
        }
    }
}
