using System.Collections.Generic;
using ArcCreate.Packages;
using ConsolesForever.Core;
using ConsolesForever.Items;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainRoutes
{
    private const int QuietTicks = ChainRoute.Lifetime - 20;

    private readonly List<ChainRoute> _routes = new();
    private int _age;
    private bool _hasChanged;

    internal bool IsNews => _hasChanged || _age > QuietTicks;

    internal void Tick()
    {
        for (int i = _routes.Count - 1; i >= 0; i--)
        {
            if (--_routes[i].TimeLeft > 0)
                continue;
            _routes.RemoveAt(i);
            _hasChanged = true;
        }

        _age++;
    }

    internal void Settle()
    {
        _hasChanged = false;
        _age = 0;
    }

    internal void AddPort(string address, BlockPos link) => Insert(ChainRoute.ToPort(address, link));

    internal void RemovePort(string address)
    {
        for (int i = _routes.Count - 1; i >= 0; i--)
            if (_routes[i].IsEnd && _routes[i].Address == address)
                _routes.RemoveAt(i);
        _hasChanged = true;
    }

    internal BlockPos FindExit(ItemInstance box)
    {
        string written = PackageAddress.Read(box);
        foreach (ChainRoute route in _routes)
            if (PackageAddress.Matches(written, route.Address))
                return route.Next;
        return BlockPos.Zero;
    }

    internal void AdvertiseTo(BlockPos link, ChainRoutes other)
    {
        BlockPos back = BlockPos.Zero - link;
        foreach (ChainRoute route in _routes)
            if (route.IsEnd || route.Next != link)
                other.Insert(route.From(back));
        for (int i = other._routes.Count - 1; i >= 0; i--)
        {
            ChainRoute route = other._routes[i];
            if (route.TimeLeft < ChainRoute.Lifetime && !route.IsEnd && route.Next == back)
                other._routes.RemoveAt(i);
        }
    }

    private void Insert(ChainRoute route)
    {
        int place = 0;
        for (int i = 0; i < _routes.Count && _routes[i].Distance <= route.Distance; i++)
        {
            ChainRoute known = _routes[i];
            if (known.Address == route.Address)
            {
                if (known.Distance == route.Distance && known.Next == route.Next)
                    known.TimeLeft = ChainRoute.Lifetime;
                return;
            }

            place = i + 1;
        }

        _routes.Insert(place, route);
        _hasChanged = true;
    }
}
