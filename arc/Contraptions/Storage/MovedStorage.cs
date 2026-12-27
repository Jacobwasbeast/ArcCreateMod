using System.Collections.Generic;
using Arc.Api.Transfer;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Fluids;
using ArcCreate.Logistics;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Contraptions.Storage;

internal sealed class MovedStorage
{
    private const int SyncInterval = 8;

    private readonly List<Contraption> _holders = new();
    private readonly Dictionary<BlockPos, MovedItems> _items = new();
    private readonly List<IMovedPart> _parts = new();
    private readonly List<IMovedPart> _shown = new();
    private readonly List<CountedInventory> _reachable = new();
    private readonly CountedStorage _allItems;
    private int _untilSync;

    internal MovedStorage(Contraption contraption)
    {
        _holders.Add(contraption);
        var shared = new List<CountedInventory>();
        var fuel = new List<CountedInventory>();
        var fluids = new List<IStorage<FluidVariant>>();
        foreach (MovedBlock block in contraption.Blocks.Values)
        {
            if (block.Data == null)
                continue;
            if (ItemMount.Of(block.State) is { } mount)
            {
                var items = new MovedItems(block, mount);
                _items.Add(block.Pos, items);
                if (mount.IsShared)
                    shared.Add(items);
                if (mount.IsShared && mount.HoldsFuel)
                    fuel.Add(items);
                Add(items);
            }

            if (block.State.GetBlock() is IMovedFluidHolder holder && holder.Mount(block) is { } fluid)
            {
                fluids.Add(fluid.Storage);
                Add(fluid);
            }
        }

        Items = new CountedStorage(shared);
        Fuel = new CountedStorage(fuel);
        _reachable.AddRange(shared);
        _allItems = new CountedStorage(_reachable);
        Fluids = new JoinedFluids(fluids);
    }

    internal ICombinedStorage Items { get; }
    internal ICombinedStorage AllItems => _allItems;
    internal IReadOnlyList<CountedInventory> Inventories => _reachable;
    internal int ItemVersion => _allItems.Version;
    internal ICombinedStorage Fuel { get; }
    internal IStorage<FluidVariant> Fluids { get; }

    internal static void Prepare(BlockEntity entity)
    {
        (entity as RandomizableLockableContainerBlockEntity)?.UnpackLootTable(null);
    }

    internal MovedItems Find(BlockPos local) => _items.TryGetValue(local, out MovedItems items) ? items : null;

    internal void Join(Contraption holder) => _holders.Add(holder);

    internal void Leave(Contraption holder) => _holders.Remove(holder);

    internal void Borrow(IContainer owner) => _reachable.Add(new BorrowedInventory(owner));

    internal void Tick()
    {
        if (_untilSync > 0)
        {
            _untilSync--;
            return;
        }

        if (WriteChanges(_shown))
            _untilSync = SyncInterval;
    }

    internal void Write() => WriteChanges(_parts);

    internal void DropContents(Level level, BlockPos local, BlockPos pos)
    {
        if (Find(local) is { } items)
            Containers.DropContents(level, pos, items);
    }

    private void Add(IMovedPart part)
    {
        _parts.Add(part);
        if (part.IsShown)
            _shown.Add(part);
    }

    private bool WriteChanges(List<IMovedPart> parts)
    {
        bool wrote = false;
        foreach (IMovedPart part in parts)
        {
            if (!part.IsChanged)
                continue;
            wrote = true;
            part.Write();
            if (part.IsShown)
                Show(part.Block);
        }

        return wrote;
    }

    private void Show(MovedBlock block)
    {
        foreach (Contraption holder in _holders)
            if (holder.Entity != null)
                ContraptionPackets.SendBlockData(holder.Entity, block);
    }
}
