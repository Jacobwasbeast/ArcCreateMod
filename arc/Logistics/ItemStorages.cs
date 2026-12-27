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
        Predicate<ItemInstance> accepts)
    {
        using var transaction = Transaction.OpenOuter();
        var views = new List<IStorageView<ItemVariant>>();
        storage.GetViews(transaction, views);
        foreach (IStorageView<ItemVariant> view in views)
        {
            if (view.Resource.IsBlank || view.Amount <= 0)
                continue;
            ItemVariant resource = view.Resource;
            int limit = Math.Min(most, resource.ToStack().GetMaxStackSize());
            using Transaction attempt = transaction.OpenNested();
            int taken = (int)storage.Extract(resource, limit, attempt);
            if (taken == 0 || exactly && taken < most)
                continue;
            ItemInstance stack = resource.ToStack(taken);
            if (!accepts(stack))
                continue;
            attempt.Commit();
            transaction.Commit();
            return stack;
        }

        return ItemInstance.Empty;
    }
}
