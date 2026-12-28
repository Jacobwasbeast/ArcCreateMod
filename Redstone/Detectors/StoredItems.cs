using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Redstone.Detectors;

internal sealed class StoredItems
{
    private const int FullStack = 64;

    private readonly List<IStorageView<ItemVariant>> _views = new();
    private IContainer _container;
    private IStorage<ItemVariant> _storage;
    private IVersioned _seen;
    private int _seenVersion;

    internal bool Exist => _container != null || _storage != null;

    internal bool AreUnchanged => _seen != null && ReferenceEquals(_container, _seen) && _seen.Version == _seenVersion;

    internal static bool ExistAt(Level level, BlockPos pos) => ItemStorage.Sided.Find(level, pos, null) != null;

    internal void Find(Level level, BlockPos pos)
    {
        _container = null;
        _storage = null;
        if (!level.HasChunkAt(pos))
            return;
        if (level.GetBlockState(pos).GetBlock() is IWorldlyContainerHolder || level.GetBlockEntity(pos) is IContainer)
            _container = HopperBlockEntity.GetContainerAt(level, pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5);
        if (_container == null)
            _storage = ItemStorage.Sided.Find(level, pos, null);
    }

    internal void Remember()
    {
        _seen = _container as IVersioned;
        _seenVersion = _seen?.Version ?? 0;
    }

    internal void Forget() => _seen = null;

    internal bool Hold(Predicate<ItemInstance> accepts) => !FindFirst(accepts).IsEmpty();

    internal ItemInstance FindFirst(Predicate<ItemInstance> accepts)
    {
        if (_container != null)
        {
            for (uint slot = 0; slot < _container.GetContainerSize(); slot++)
            {
                ItemInstance stack = _container.GetItem(slot);
                if (!stack.IsEmpty() && accepts(stack))
                    return stack;
            }

            return ItemInstance.Empty;
        }

        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(transaction);
        foreach (IStorageView<ItemVariant> view in _views)
            if (!view.Resource.IsBlank && view.Amount > 0 && view.Resource.ToStack() is var stack && accepts(stack))
                return stack;
        return ItemInstance.Empty;
    }

    internal void Count(ItemFilter filter, out long amount, out long room)
    {
        amount = 0;
        room = 0;
        if (_container != null)
        {
            for (uint slot = 0; slot < _container.GetContainerSize(); slot++)
            {
                ItemInstance stack = _container.GetItem(slot);
                int most = stack.IsEmpty() ? FullStack : stack.GetMaxStackSize();
                room += Math.Min(most, _container.GetMaxStackSize());
                if (!stack.IsEmpty() && filter.Accepts(stack))
                    amount += stack.GetCount();
            }

            return;
        }

        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(transaction);
        foreach (IStorageView<ItemVariant> view in _views)
        {
            room += view.Capacity;
            if (!view.Resource.IsBlank && filter.Accepts(view.Resource.ToStack()))
                amount += view.Amount;
        }
    }

    internal void Tally(ItemFilter filter, Dictionary<ItemVariant, long> amounts)
    {
        if (_container != null)
        {
            for (uint slot = 0; slot < _container.GetContainerSize(); slot++)
            {
                ItemInstance stack = _container.GetItem(slot);
                if (!stack.IsEmpty() && filter.Accepts(stack))
                    Add(amounts, ItemVariant.Of(stack), stack.GetCount());
            }

            return;
        }

        using Transaction transaction = Transaction.OpenOuter();
        CollectViews(transaction);
        foreach (IStorageView<ItemVariant> view in _views)
            if (!view.Resource.IsBlank && view.Amount > 0 && filter.Accepts(view.Resource.ToStack()))
                Add(amounts, view.Resource, view.Amount);
    }

    private static void Add(Dictionary<ItemVariant, long> amounts, ItemVariant item, long amount)
    {
        amounts[item] = amounts.GetValueOrDefault(item) + amount;
    }

    private void CollectViews(Transaction transaction)
    {
        _views.Clear();
        _storage.GetViews(transaction, _views);
    }
}
