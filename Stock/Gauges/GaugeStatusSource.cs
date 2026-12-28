using System.Collections.Generic;
using ArcCreate.Redstone.DisplayLinks;
using ArcCreate.Redstone.DisplayLinks.Sources;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeStatusSource : ListSource
{
    private const string EnoughMark = "\u2714 ";
    private const string PromisedMark = "\u2191 ";
    private const string MissingMark = "\u25aa ";
    private const string IdleMark = "  ";

    internal GaugeStatusSource() : base("gauge_status")
    {
    }

    protected override bool IsSorted => false;

    protected override void Collect(DisplayContext context, List<ListEntry> entries)
    {
        foreach (GaugePlace place in context.Link.Gauges.Places)
            if (GaugePanel.Find(context.Level, place) is { } panel)
                entries.Add(new ListEntry(panel.Stock.Stored, GetMark(panel) + panel.Item.GetHoverName()));
    }

    private static string GetMark(GaugePanel panel)
    {
        if (panel.Demand == 0)
            return IdleMark;
        return panel.Stock.IsEnough ? EnoughMark : panel.Stock.Promised != 0 ? PromisedMark : MissingMark;
    }
}
