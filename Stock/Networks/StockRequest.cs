using System;
using System.Collections.Generic;
using ArcCreate.Packages.Orders;
using ArcCreate.Packages.Packagers;
using ArcCreate.Stock.Links;

namespace ArcCreate.Stock.Networks;

internal sealed class StockRequest
{
    private readonly List<(PackagerBlockEntity Packager, List<PackagingRequest> Requests)> _work = new();
    private readonly List<StockLinkBlockEntity> _used = new();
    private readonly string _address;
    private readonly int _orderId;
    private PackageOrder _context;

    private StockRequest(PackageOrder order, string address, int orderId)
    {
        _context = order;
        _address = address;
        _orderId = orderId;
    }

    internal static bool Send(long network, int longestQueue, PackageOrder order, InventoryPlace? ignored,
        string address)
    {
        if (order.IsEmpty)
            return false;
        StockRequest request = Plan(network, order, ignored, address);
        if (request.IsBlocked(longestQueue))
            return false;
        request.Perform();
        return true;
    }

    internal static StockRequest Plan(long network, PackageOrder order, InventoryPlace? ignored, string address)
    {
        var request = new StockRequest(order, address, Random.Shared.Next(int.MinValue, int.MaxValue));
        List<StockLinkBlockEntity> links = ChooseLinks(network, ignored);
        bool isComplete = false;
        foreach (CountedItem wanted in order.Stacks)
            if (!wanted.Stack.IsEmpty() && wanted.Count > 0)
                isComplete = request.Assign(wanted, links);
        if (isComplete)
            request.MarkLast();
        return request;
    }

    internal bool IsBlocked(int longestQueue)
    {
        foreach ((PackagerBlockEntity packager, _) in _work)
            if (packager.IsTooBusy(longestQueue))
                return true;
        return false;
    }

    internal void Perform()
    {
        foreach ((PackagerBlockEntity packager, List<PackagingRequest> requests) in _work)
            packager.Fulfil(requests);
    }

    private static List<StockLinkBlockEntity> ChooseLinks(long network, InventoryPlace? ignored)
    {
        var chosen = new List<StockLinkBlockEntity>();
        var shared = new Dictionary<InventoryPlace, List<StockLinkBlockEntity>>();
        foreach (StockLinkBlockEntity link in PresentLinks.Of(network))
        {
            if (link.FindPackager() is not { } packager || StockLinkBlockEntity.IsIgnored(packager, ignored))
                continue;
            if (packager.Target.FindPlace() is not { } place)
            {
                chosen.Add(link);
                continue;
            }

            if (!shared.TryGetValue(place, out List<StockLinkBlockEntity> group))
                shared.Add(place, group = new List<StockLinkBlockEntity>());
            group.Add(link);
        }

        foreach (List<StockLinkBlockEntity> group in shared.Values)
            chosen.Add(group[Random.Shared.Next(group.Count)]);
        chosen.Sort((first, second) => first.Power.CompareTo(second.Power));
        return chosen;
    }

    private bool Assign(CountedItem wanted, List<StockLinkBlockEntity> links)
    {
        int left = wanted.Count;
        foreach (StockLinkBlockEntity link in links)
        {
            PackagerBlockEntity packager = link.FindPackager();
            int count = Math.Min(left, packager.CountItems().CountOf(wanted.Stack));
            if (count == 0)
                continue;
            int index = _used.IndexOf(link);
            if (index < 0)
            {
                index = _used.Count;
                _used.Add(link);
            }

            GetRequests(packager).Add(new PackagingRequest(wanted, count, _address, index, _orderId, _context));
            _context = null;
            left -= count;
            if (left == 0)
                return true;
        }

        return false;
    }

    private void MarkLast()
    {
        foreach ((_, List<PackagingRequest> requests) in _work)
            foreach (PackagingRequest request in requests)
                request.IsLastLink = request.Link == _used.Count - 1;
    }

    private List<PackagingRequest> GetRequests(PackagerBlockEntity packager)
    {
        foreach ((PackagerBlockEntity known, List<PackagingRequest> requests) in _work)
            if (known == packager)
                return requests;
        var added = new List<PackagingRequest>();
        _work.Add((packager, added));
        return added;
    }
}
