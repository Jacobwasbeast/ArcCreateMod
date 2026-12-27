using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Items;

namespace ArcCreate.Logistics;

internal static class ItemStorages
{
    internal static bool Insert(IStorage<ItemVariant> storage, ItemInstance stack, bool simulate, out int moved)
    {
        using var transaction = Transaction.OpenOuter();
        moved = (int)storage.Insert(ItemVariant.Of(stack), stack.GetCount(), transaction);
        if (!simulate)
            transaction.Commit();
        return moved > 0;
    }

    internal static ItemInstance Take(IStorage<ItemVariant> storage, int most, bool exactly,
        Predicate<ItemInstance> accepts, bool simulate = false)
    {
        using var transaction = Transaction.OpenOuter();
        var views = new List<IStorageView<ItemVariant>>();
        var combined = storage as ICombinedStorage;
        int parts = combined?.PartCount ?? 1;
        for (int part = 0; part < parts; part++)
        {
            views.Clear();
            if (combined == null)
                storage.GetViews(transaction, views);
            else
                combined.GetPartViews(part, transaction, views);
            foreach (IStorageView<ItemVariant> view in views)
            {
                ItemInstance stack = Take(storage, view, most, exactly, accepts, transaction);
                if (stack.IsEmpty())
                    continue;
                if (!simulate)
                    transaction.Commit();
                return stack;
            }
        }

        return ItemInstance.Empty;
    }

    private static ItemInstance Take(IStorage<ItemVariant> storage, IStorageView<ItemVariant> view, int most,
        bool exactly, Predicate<ItemInstance> accepts, Transaction transaction)
    {
        ItemVariant resource = view.Resource;
        if (resource.IsBlank || view.Amount <= 0)
            return ItemInstance.Empty;
        int limit = Math.Min(most, resource.ToStack().GetMaxStackSize());
        using Transaction attempt = transaction.OpenNested();
        int taken = (int)storage.Extract(resource, limit, attempt);
        if (taken == 0 || exactly && taken < most)
            return ItemInstance.Empty;
        ItemInstance stack = resource.ToStack(taken);
        if (!accepts(stack))
            return ItemInstance.Empty;
        attempt.Commit();
        return stack;
    }
}
