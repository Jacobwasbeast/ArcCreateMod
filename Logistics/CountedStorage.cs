using System;
using System.Collections.Generic;
using Arc.Api.Transfer;

namespace ArcCreate.Logistics;

internal sealed class CountedStorage : ICombinedStorage, IVersioned
{
    private readonly IReadOnlyList<CountedInventory> _inventories;

    internal CountedStorage(IReadOnlyList<CountedInventory> inventories)
    {
        _inventories = inventories;
    }

    public int PartCount => _inventories.Count;

    public int Version
    {
        get
        {
            int version = 0;
            for (int i = 0; i < _inventories.Count; i++)
                version += _inventories[i].Version;
            return version;
        }
    }

    public long Insert(ItemVariant resource, long maxAmount, Transaction transaction)
    {
        long left = maxAmount;
        for (int i = 0; i < _inventories.Count && left > 0; i++)
        {
            int room = _inventories[i].CountRoomBeside(resource);
            if (room > 0)
                left -= _inventories[i].Storage.Insert(resource, Math.Min(left, room), transaction);
        }

        for (int i = 0; i < _inventories.Count && left > 0; i++)
            if (_inventories[i].HasEmptySlot)
                left -= _inventories[i].Storage.Insert(resource, left, transaction);
        return maxAmount - left;
    }

    public long Extract(ItemVariant resource, long maxAmount, Transaction transaction)
    {
        long left = maxAmount;
        for (int i = 0; i < _inventories.Count && left > 0; i++)
            if (!_inventories[i].IsEmpty())
                left -= _inventories[i].Storage.Extract(resource, left, transaction);
        return maxAmount - left;
    }

    public void GetViews(Transaction transaction, List<IStorageView<ItemVariant>> views)
    {
        for (int i = 0; i < _inventories.Count; i++)
            GetPartViews(i, transaction, views);
    }

    public void GetPartViews(int part, Transaction transaction, List<IStorageView<ItemVariant>> views)
    {
        if (!_inventories[part].IsEmpty())
            _inventories[part].Storage.GetViews(transaction, views);
    }
}
