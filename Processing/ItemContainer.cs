using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Processing;

internal sealed class ItemContainer
{
    private readonly SimpleContainer _slot = new("", 1);
    private readonly ContainerItemContext _context;

    internal ItemContainer(ItemInstance stack)
    {
        ItemInstance one = stack.Copy();
        one.SetCount(1);
        _slot.SetItem(0, one);
        _context = ContainerItemContext.OfSlot(_slot, 0);
    }

    internal ItemInstance Item => _slot.GetItem(0);

    internal bool HasRoom()
    {
        using Transaction transaction = Transaction.OpenOuter();
        if (_context.Find(FluidStorage.Item, transaction) is not { } storage)
            return false;
        var views = new List<IStorageView<FluidVariant>>();
        storage.GetViews(transaction, views);
        if (views.Count == 0)
            return true;
        foreach (IStorageView<FluidVariant> view in views)
            if (view.Amount < view.Capacity)
                return true;
        return false;
    }

    internal List<FluidVariant> FindFluids()
    {
        using Transaction transaction = Transaction.OpenOuter();
        if (_context.Find(FluidStorage.Item, transaction) is not { } storage)
            return null;
        var views = new List<IStorageView<FluidVariant>>();
        storage.GetViews(transaction, views);
        return views.ConvertAll(view => view.Resource);
    }

    internal long Fill(FluidVariant fluid)
    {
        using Transaction transaction = Transaction.OpenOuter();
        long amount = _context.Find(FluidStorage.Item, transaction)?.Insert(fluid, FluidConstants.Bucket,
            transaction) ?? 0;
        transaction.Commit();
        return amount;
    }

    internal (FluidVariant Fluid, long Amount) Drain()
    {
        using Transaction transaction = Transaction.OpenOuter();
        if (_context.Find(FluidStorage.Item, transaction) is not { } storage)
            return (FluidVariant.Blank, 0);
        var views = new List<IStorageView<FluidVariant>>();
        storage.GetViews(transaction, views);
        foreach (IStorageView<FluidVariant> view in views)
        {
            FluidVariant fluid = view.Resource;
            long amount = fluid.IsBlank ? 0 : storage.Extract(fluid, FluidConstants.Bucket, transaction);
            if (amount == 0)
                continue;
            transaction.Commit();
            return (fluid, amount);
        }

        return (FluidVariant.Blank, 0);
    }
}
