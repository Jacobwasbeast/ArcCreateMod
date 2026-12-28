using System.Collections.Generic;
using Arc.Api.Transfer;
using ConsolesForever.Items;

namespace ArcCreate.Schematics.Requirements;

internal sealed class MaterialStore
{
    private readonly List<IStorageView<ItemVariant>> _views = new();

    internal List<IStorage<ItemVariant>> Storages { get; } = new();
    internal bool IsEndless { get; set; }

    internal StackRequirement Take(ItemRequirement cost)
    {
        if (IsEndless || cost.IsEmpty)
            return null;
        using var transaction = Transaction.OpenOuter();
        foreach (StackRequirement needed in cost.Stacks)
            if (!Take(needed, transaction))
                return needed;
        transaction.Commit();
        return null;
    }

    private bool Take(StackRequirement needed, Transaction transaction)
    {
        int left = needed.IsWorn ? 1 : needed.Stack.GetCount();
        foreach (IStorage<ItemVariant> storage in Storages)
        {
            _views.Clear();
            storage.GetViews(transaction, _views);
            foreach (IStorageView<ItemVariant> view in _views)
            {
                ItemVariant item = view.Resource;
                if (item.IsBlank || item.Item != needed.Stack.GetItem() || view.Amount <= 0 ||
                    !needed.Matches(item.ToStack()))
                    continue;
                int taken = (int)storage.Extract(item, left, transaction);
                left -= taken;
                if (taken > 0 && needed.IsWorn)
                    ReturnWorn(storage, item.ToStack(), transaction);
                if (left == 0)
                    return true;
            }
        }

        return false;
    }

    private static void ReturnWorn(IStorage<ItemVariant> storage, ItemInstance tool, Transaction transaction)
    {
        tool.AuxValue++;
        if (tool.AuxValue <= tool.GetMaxDamage())
            storage.Insert(ItemVariant.Of(tool), 1, transaction);
    }
}
