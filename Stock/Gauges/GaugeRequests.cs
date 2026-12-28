using System;
using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Packages.Orders;
using ArcCreate.Settings.Server;
using ArcCreate.Stock.Networks;
using ConsolesForever.Items;

namespace ArcCreate.Stock.Gauges;

internal static class GaugeRequests
{
    private const int MostStacks = 9;

    internal static void Hasten(GaugePanel panel) => panel.Timer = LogisticsSettings.GaugeInterval.Value / 2;

    internal static void Tick(GaugePanel panel)
    {
        bool isRestocker = panel.Gauge.IsRestocker;
        if (panel.Inputs.Count == 0 && !isRestocker)
            return;
        if (isRestocker)
            panel.OwnPromises.Tick();
        if (panel.Stock.IsEnough || panel.Stock.IsPromised || panel.Stock.IsWaiting || panel.IsPaused)
            return;
        if (panel.Timer > 0)
        {
            panel.Timer = Math.Min(panel.Timer, LogisticsSettings.GaugeInterval.Value) - 1;
            return;
        }

        panel.Timer = LogisticsSettings.GaugeInterval.Value;
        if (string.IsNullOrWhiteSpace(panel.Settings.Address))
            return;
        if (isRestocker)
            Restock(panel);
        else
            SendInputs(panel);
    }

    private static void SendInputs(GaugePanel panel)
    {
        var orders = new Dictionary<long, List<CountedItem>>();
        var sources = new List<GaugePanel>(panel.Inputs.Count);
        foreach (GaugeWire input in panel.Inputs)
        {
            if (GaugePanel.Find(panel.Level, input.From) is not { } source)
                return;
            sources.Add(source);
            if (!orders.TryGetValue(source.Network, out List<CountedItem> order))
                orders.Add(source.Network, order = new List<CountedItem>());
            if (Find(order, source.Item) is { } known)
                known.Count += input.Amount;
            else
                order.Add(new CountedItem(source.Item, input.Amount));
        }

        bool isComplete = true;
        var answers = new List<(GaugePlace From, bool IsSent)>(sources.Count);
        foreach (GaugePanel source in sources)
        {
            int wanted = Find(orders[source.Network], source.Item).Count;
            bool isStocked = wanted > 0 && !source.Item.IsEmpty() &&
                             StockSummaries.GetExact(source.Network).CountOf(source.Item) >= wanted;
            isComplete &= isStocked;
            answers.Add((source.Place, isStocked));
        }

        GaugePackets.Answer(panel, answers);
        if (!isComplete || !Send(orders, panel.Settings))
            return;
        LogisticsAdvancements.FactoryGauge.AwardTo(panel.Gauge);
        StockNetworks.Find(panel.Network)?.Promises.Add(panel.Item, panel.Settings.Output);
    }

    private static bool Send(Dictionary<long, List<CountedItem>> orders, GaugeSettings settings)
    {
        IReadOnlyList<CraftOrder> crafts = settings.Pattern.Count == 0
            ? Array.Empty<CraftOrder>()
            : new[] { new CraftOrder(settings.Pattern, 1) };
        var requests = new List<StockRequest>(orders.Count);
        foreach (KeyValuePair<long, List<CountedItem>> order in orders)
        {
            StockRequest request = StockRequest.Plan(order.Key, new PackageOrder(order.Value, crafts), null,
                settings.Address);
            if (request.IsBlocked(QueueLimits.Restocking))
                return false;
            requests.Add(request);
        }

        foreach (StockRequest request in requests)
            request.Perform();
        return true;
    }

    private static void Restock(GaugePanel panel)
    {
        if (panel.Item.IsEmpty() || panel.Gauge.FindPackager() is not { } packager ||
            packager.Target.FindStorage() == null)
            return;
        InventoryPlace? own = packager.Target.FindPlace();
        int available = StockSummaries.CountOf(panel.Network, panel.Item, own);
        GaugePackets.Answer(panel, new List<(GaugePlace, bool)> { (panel.Place, available > 0) });
        if (available == 0)
            return;
        int missing = Math.Clamp(panel.Demand - panel.Stock.Promised - panel.Stock.Stored, 0,
            panel.Item.GetMaxStackSize() * MostStacks);
        var wanted = new CountedItem(panel.Item, Math.Min(missing, available));
        if (!StockRequest.Send(panel.Network, QueueLimits.Restocking, PackageOrder.OfItems(new[] { wanted }), own,
                panel.Settings.Address))
            return;
        panel.OwnPromises.Add(wanted.Stack, wanted.Count);
        LogisticsAdvancements.FactoryGauge.AwardTo(panel.Gauge);
    }

    private static CountedItem Find(List<CountedItem> items, ItemInstance stack)
    {
        foreach (CountedItem item in items)
            if (item.Is(stack))
                return item;
        return null;
    }
}
