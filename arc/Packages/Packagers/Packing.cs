using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Packages.Orders;
using ConsolesForever.Items;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Packages.Packagers;

internal sealed class Packing
{
    private const int FullStack = 64;

    private readonly PackageLoad _load = new();
    private readonly List<IStorageView<ItemVariant>> _views = new();
    private readonly IStorage<ItemVariant> _storage;
    private bool _isLast;
    private PackageOrder _order;

    internal Packing(IStorage<ItemVariant> storage)
    {
        _storage = storage;
    }

    internal PackageLoad Load => _load;

    internal ItemInstance PackAnything(string address, Random random)
    {
        using (Transaction transaction = Transaction.OpenOuter())
        {
            _storage.GetViews(transaction, _views);
            FillWithAnything(transaction);
            transaction.Commit();
        }

        if (_load.IsEmpty)
            return ItemInstance.Empty;
        ItemInstance box = _load.ToBox(random);
        PackageAddress.Write(box, address);
        return box;
    }

    internal ItemInstance Pack(List<PackagingRequest> requests, Random random)
    {
        PackagingRequest first = requests[0];
        int index = first.Packages++;
        _order = first.Order;
        using (Transaction transaction = Transaction.OpenOuter())
        {
            _storage.GetViews(transaction, _views);
            Fill(requests, transaction);
            transaction.Commit();
        }

        if (_load.IsEmpty)
        {
            requests.RemoveAt(0);
            return ItemInstance.Empty;
        }

        ItemInstance box = _load.ToBox(random);
        PackageAddress.Write(box, first.Address);
        new PackageFragment(first.OrderId, first.Link, first.IsLastLink, index, _isLast, _order).Write(box);
        return box;
    }

    private void FillWithAnything(Transaction transaction)
    {
        for (int pass = 0; pass < PackageContents.Slots; pass++)
            foreach (IStorageView<ItemVariant> view in _views)
                if (Take(view, FullStack, null, transaction, out bool isBulky) > 0 && isBulky)
                    return;
    }

    private void Fill(List<PackagingRequest> requests, Transaction transaction)
    {
        for (int pass = 0; pass < PackageContents.Slots; pass++)
            while (FulfilOne(requests, transaction, out bool isDone))
                if (isDone)
                    return;
    }

    private bool FulfilOne(List<PackagingRequest> requests, Transaction transaction, out bool isDone)
    {
        PackagingRequest request = requests[0];
        isDone = true;
        foreach (IStorageView<ItemVariant> view in _views)
        {
            int taken = Take(view, Math.Min(FullStack, request.Count), request, transaction, out bool isBulky);
            if (taken == 0)
                continue;
            request.Count -= taken;
            if (request.Count > 0)
            {
                if (isBulky)
                    return true;
                continue;
            }

            _isLast = true;
            requests.RemoveAt(0);
            if (requests.Count == 0 || !request.ContinuesAs(requests[0]))
                return true;
            _isLast = false;
            requests[0].Packages = request.Packages;
            _order = requests[0].Order ?? _order;
            isDone = isBulky;
            return true;
        }

        return false;
    }

    private int Take(IStorageView<ItemVariant> view, int most, PackagingRequest request, Transaction transaction,
        out bool isBulky)
    {
        isBulky = false;
        ItemVariant resource = view.Resource;
        if (resource.IsBlank || view.Amount <= 0)
            return 0;
        ItemInstance stack = resource.ToStack((int)Math.Min(most, view.Amount));
        if (request != null && !request.Wants(stack))
            return 0;
        isBulky = PackageLoad.IsBulky(stack);
        if (isBulky && !_load.IsEmpty)
            return 0;
        int taken = (int)view.Extract(resource, _load.CountRoom(stack), transaction);
        if (taken == 0)
            return 0;
        _load.Add(resource.ToStack(taken));
        return taken;
    }
}
