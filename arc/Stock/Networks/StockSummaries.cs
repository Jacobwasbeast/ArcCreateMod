using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ArcCreate.Stock.Links;
using ConsolesForever.Items;

namespace ArcCreate.Stock.Networks;

internal static class StockSummaries
{
    private const int RecentTicks = 20;

    private static readonly SummaryCache s_recent = new(RecentTicks);
    private static readonly SummaryCache s_exact = new(1);
    private static int s_now;

    internal static ItemSummary GetRecent(long network) => Get(s_recent, network);

    internal static ItemSummary GetExact(long network) => Get(s_exact, network);

    internal static int CountOf(long network, ItemInstance stack, InventoryPlace? ignored)
    {
        int count = 0;
        foreach (StockLinkBlockEntity link in PresentLinks.Of(network))
            count += link.CountItems(ignored).CountOf(stack);
        return count;
    }

    internal static void Take(long network, IReadOnlyList<ItemInstance> taken)
    {
        if (s_exact.Find(network, s_now) is not { } summary)
            return;
        foreach (ItemInstance stack in taken)
            summary.Add(stack, -Math.Min(summary.CountOf(stack), stack.GetCount()));
    }

    internal static void Renew(long network) => s_recent.Forget(network);

    internal static void Tick() => s_now++;

    internal static void Clear()
    {
        s_recent.Clear();
        s_exact.Clear();
    }

    private static ItemSummary Get(SummaryCache cache, long network)
    {
        return cache.Find(network, s_now) ?? cache.Keep(network, Count(network), s_now);
    }

    private static ItemSummary Count(long network)
    {
        var summary = new ItemSummary();
        var counted = new HashSet<InventoryPlace>();
        foreach (StockLinkBlockEntity link in PresentLinks.Of(network))
        {
            if (link.FindPackager() is not { } packager ||
                packager.Target.FindPlace() is { } place && !counted.Add(place))
                continue;
            summary.Add(packager.CountItems());
            summary.Links++;
        }

        return summary;
    }
}
