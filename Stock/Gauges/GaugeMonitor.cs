using ArcCreate.Stock.Networks;
using ConsolesForever.Items;

namespace ArcCreate.Stock.Gauges;

internal sealed class GaugeMonitor
{
    private const int RestockerInterval = 10;
    private const float ConfirmVolume = 0.075f;

    private readonly GaugePanel _panel;

    internal GaugeMonitor(GaugePanel panel)
    {
        _panel = panel;
    }

    internal PromiseQueue FindPromises()
    {
        return _panel.Gauge.IsRestocker ? _panel.OwnPromises : StockNetworks.Find(_panel.Network)?.Promises;
    }

    internal void Tick(int age)
    {
        if (_panel.Gauge.IsRestocker && age % RestockerInterval != 0)
            return;
        GaugeStock last = _panel.Stock;
        GaugeStock stock = Measure(last);
        if (stock == last)
            return;
        _panel.Stock = stock;
        _panel.Gauge.MarkChanged();
        if (stock.IsEnough == last.IsEnough)
            return;
        if (stock.IsEnough && _panel.Demand > 0)
            StockSounds.Confirm(_panel.Level, _panel.Gauge.Pos, ConfirmVolume);
        GaugeConnections.NotifyLinks(_panel);
    }

    private GaugeStock Measure(GaugeStock last)
    {
        int missingLinks = CountMissingLinks();
        if (missingLinks == 0 && last.IsWaiting && !_panel.Gauge.IsRestocker)
            StockSummaries.Renew(_panel.Network);
        ItemInstance item = _panel.Item;
        if (item.IsEmpty())
            return new GaugeStock(0, 0, missingLinks, true, true);
        int stored = CountStored();
        int promised = FindPromises()?.CountPromised(item, _panel.Settings.ExpiryTicks) ?? 0;
        return new GaugeStock(stored, promised, missingLinks, stored >= _panel.Demand,
            (long)stored + promised >= _panel.Demand);
    }

    private int CountStored()
    {
        if (!_panel.Gauge.IsRestocker)
            return StockSummaries.GetRecent(_panel.Network).CountOf(_panel.Item);
        return _panel.Gauge.FindPackager()?.CountItems().CountOf(_panel.Item) ?? 0;
    }

    private int CountMissingLinks()
    {
        if (_panel.Gauge.IsRestocker)
            return _panel.Gauge.FindPackager() == null ? 1 : 0;
        return StockNetworks.Find(_panel.Network) is { } network
            ? network.LinkCount - PresentLinks.Of(_panel.Network).Count
            : 0;
    }
}
