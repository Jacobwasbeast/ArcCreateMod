using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Crates;
using ArcCreate.Schematics.Requirements;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Schematics.Cannon;

internal sealed class CannonSupply
{
    private readonly MaterialStore _store = new();
    private readonly List<IStorageView<ItemVariant>> _views = new();

    internal bool HasCrate => _store.IsEndless;

    internal void Find(Level level, BlockPos cannon)
    {
        _store.IsEndless = false;
        _store.Storages.Clear();
        foreach (Direction side in Direction.Values)
        {
            BlockPos pos = cannon.Relative(side);
            if (!level.HasChunkAt(pos))
                continue;
            _store.IsEndless |= level.GetBlockState(pos).GetBlock() is CreativeCrateBlock;
            if (ItemStorage.Sided.Find(level, pos, side.GetOpposite()) is { } storage)
                _store.Storages.Add(storage);
        }
    }

    internal bool TakeGunpowder()
    {
        foreach (IStorage<ItemVariant> storage in _store.Storages)
            if (!ItemStorages.Take(storage, 1, true, stack => stack.GetItem() == Items.Gunpowder).IsEmpty())
                return true;
        return false;
    }

    internal StackRequirement Take(ItemRequirement cost) => _store.Take(cost);

    internal void CountInto(MaterialList list)
    {
        using var transaction = Transaction.OpenOuter();
        foreach (IStorage<ItemVariant> storage in _store.Storages)
        {
            _views.Clear();
            storage.GetViews(transaction, _views);
            foreach (IStorageView<ItemVariant> view in _views)
                if (!view.Resource.IsBlank && view.Amount > 0)
                    list.AddStored(view.Resource.Item, (int)Math.Min(view.Amount, int.MaxValue));
        }
    }
}
