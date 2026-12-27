using System;
using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Logistics;
using ArcCreate.Packages.Orders;
using ArcCreate.Portable;
using ArcCreate.Stock.Networks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Packagers;

internal sealed class PackagerTarget
{
    private readonly PackagerBlockEntity _packager;
    private readonly List<IStorageView<ItemVariant>> _views = new();
    private IVersioned _seen;
    private int _seenVersion;

    internal PackagerTarget(PackagerBlockEntity packager)
    {
        _packager = packager;
    }

    internal BlockPos Pos => _packager.Pos.Relative(_packager.Facing.GetOpposite());
    private Level Level => _packager.Level;

    internal static bool CanServe(BlockEntity entity)
    {
        return entity is not null and not PackagerBlockEntity and not InterfaceBlockEntity;
    }

    internal IStorage<ItemVariant> FindStorage()
    {
        BlockPos pos = Pos;
        return Level.HasChunkAt(pos) && CanServe(Level.GetBlockEntity(pos))
            ? ItemStorage.Sided.Find(Level, pos, _packager.Facing)
            : null;
    }

    internal InventoryPlace? FindPlace()
    {
        BlockPos pos = Pos;
        return Level.HasChunkAt(pos) && CanServe(Level.GetBlockEntity(pos))
            ? InventoryPlace.Find(Level, pos, _packager.Facing)
            : null;
    }

    internal bool IsUnchanged(IStorage<ItemVariant> storage)
    {
        return storage is IVersioned versioned && ReferenceEquals(versioned, _seen) &&
               versioned.Version == _seenVersion;
    }

    internal void Remember(IStorage<ItemVariant> storage)
    {
        _seen = storage as IVersioned;
        _seenVersion = _seen?.Version ?? 0;
    }

    internal ItemSummary Count(IStorage<ItemVariant> storage)
    {
        var summary = new ItemSummary();
        if (storage == null)
            return summary;
        using Transaction transaction = Transaction.OpenOuter();
        _views.Clear();
        storage.GetViews(transaction, _views);
        foreach (IStorageView<ItemVariant> view in _views)
        {
            ItemVariant resource = view.Resource;
            if (!resource.IsBlank && view.Amount > 0)
                summary.Add(resource.ToStack(), (int)Math.Min(view.Amount, CountedItem.Endless));
        }

        _views.Clear();
        return summary;
    }

    internal bool Unpack(ItemInstance box, bool simulate)
    {
        List<ItemInstance> contents = PackageContents.Read(box);
        if (contents.Count == 0)
            return true;
        BlockPos pos = Pos;
        if (!Level.HasChunkAt(pos))
            return false;
        BlockEntity entity = Level.GetBlockEntity(pos);
        var target = entity as IUnpackTarget;
        PackageOrder order = PackageFragment.FindOrder(box);
        IStorage<ItemVariant> storage = target?.FindIntake(order) ??
                                        (entity == null ? null : ItemStorage.Sided.Find(Level, pos, _packager.Facing));
        if (storage == null || !InsertAll(storage, contents, simulate))
            return false;
        if (!simulate)
            target?.FinishUnpacking(order);
        return true;
    }

    internal static bool InsertAll(IStorage<ItemVariant> storage, List<ItemInstance> stacks, bool simulate)
    {
        using Transaction transaction = Transaction.OpenOuter();
        foreach (ItemInstance stack in stacks)
            if (storage.Insert(ItemVariant.Of(stack), stack.GetCount(), transaction) < stack.GetCount())
                return false;
        if (!simulate)
            transaction.Commit();
        return true;
    }
}
