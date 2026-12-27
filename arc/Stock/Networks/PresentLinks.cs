using System;
using System.Collections.Generic;
using ArcCreate.Stock.Links;

namespace ArcCreate.Stock.Networks;

internal static class PresentLinks
{
    private static readonly Dictionary<long, List<StockLinkBlockEntity>> s_links = new();

    internal static IReadOnlyList<StockLinkBlockEntity> Of(long network)
    {
        return s_links.TryGetValue(network, out List<StockLinkBlockEntity> links)
            ? links
            : Array.Empty<StockLinkBlockEntity>();
    }

    internal static void Add(long network, StockLinkBlockEntity link)
    {
        if (!s_links.TryGetValue(network, out List<StockLinkBlockEntity> links))
            s_links.Add(network, links = new List<StockLinkBlockEntity>());
        if (!links.Contains(link))
            links.Add(link);
    }

    internal static void Remove(long network, StockLinkBlockEntity link)
    {
        if (s_links.TryGetValue(network, out List<StockLinkBlockEntity> links) && links.Remove(link) &&
            links.Count == 0)
            s_links.Remove(network);
    }

    internal static void Clear() => s_links.Clear();
}
