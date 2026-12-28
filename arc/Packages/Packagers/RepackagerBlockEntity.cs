using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Packages.Orders;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;

namespace ArcCreate.Packages.Packagers;

public sealed class RepackagerBlockEntity : PackagerBlockEntity
{
    private readonly List<IStorageView<ItemVariant>> _views = new();

    internal override bool ServesStock => false;

    public override ulong GetType() => CreatePackages.RepackagerType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new RepackagerBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override void SendOnSignal()
    {
        if (IsOccupied || IsCoolingDown || HasQueue || Target.FindStorage() is not { } storage)
            return;
        if (TakeWhole(storage, out int orderId, out Repacking repacking) is { } whole)
        {
            string address = ReadSigns();
            if (address.Length > 0)
                PackageAddress.Write(whole, address);
            Release(whole);
            return;
        }

        if (repacking == null)
            return;
        List<CountedItem> packages = repacking.Repack(orderId, Level.Random);
        TakeParts(storage, orderId, repacking.CountParts(orderId));
        foreach (CountedItem package in packages)
            if (package.Count > 0)
                Queue(package);
    }

    protected override bool Unpack(ItemInstance box, bool simulate)
    {
        return Target.FindStorage() is { } storage &&
               PackagerTarget.InsertAll(storage, new List<ItemInstance> { box }, simulate);
    }

    private ItemInstance TakeWhole(IStorage<ItemVariant> storage, out int orderId, out Repacking complete)
    {
        var repacking = new Repacking();
        orderId = 0;
        complete = null;
        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(storage, transaction);
        foreach (IStorageView<ItemVariant> view in _views)
        {
            if (view.Resource.Item is not PackageItem || view.Amount <= 0)
                continue;
            ItemVariant resource = view.Resource;
            ItemInstance box = resource.ToStack();
            using Transaction trial = transaction.OpenNested();
            if (view.Extract(resource, 1, trial) == 0)
                continue;
            if (PackageFragment.Of(box) is not { } part)
            {
                trial.Commit();
                transaction.Commit();
                return box;
            }

            if (!repacking.Add(box, part))
                continue;
            orderId = part.OrderId;
            complete = repacking;
            return null;
        }

        return null;
    }

    private void TakeParts(IStorage<ItemVariant> storage, int orderId, int count)
    {
        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(storage, transaction);
        foreach (IStorageView<ItemVariant> view in _views)
        {
            if (count <= 0)
                break;
            ItemVariant resource = view.Resource;
            if (resource.Item is PackageItem && PackageFragment.Of(resource.ToStack())?.OrderId == orderId)
                count -= (int)view.Extract(resource, 1, transaction);
        }

        transaction.Commit();
    }

    private void CollectViews(IStorage<ItemVariant> storage, Transaction transaction)
    {
        _views.Clear();
        storage.GetViews(transaction, _views);
    }
}
