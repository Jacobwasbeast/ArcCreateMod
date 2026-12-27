using System;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Schematics.Blueprints;
using ConsolesForever.Items;
using ConsolesForever.Nbt;

namespace ArcCreate.Deployers;

internal sealed class MovedDeployer
{
    private readonly MovedBlock _block;
    private readonly DeployerInventory _inventory = new(_ => true, _ => false, () => { });
    private readonly ItemFilter _filter = new(DeployerBlockEntity.FilterTag);
    private readonly Predicate<ItemInstance> _isWanted;

    private MovedDeployer(MovedBlock block)
    {
        _block = block;
        _isWanted = _filter.Accepts;
        _filter.Load(block.Data);
        _inventory.Load(block.Data.GetCompound(DeployerBlockEntity.InventoryTag));
        Hand.Held = _inventory.Held;
        _inventory.Held = ItemInstance.Empty;
        Hand.Owner = block.Data.GetString(DeployerBlockEntity.OwnerTag);
        if (Blueprint.Read(_filter.Item) is { IsDeployed: true } blueprint)
            Printer = new MovedPrinter(blueprint);
        HoldsBlueprint = _filter.Item.GetItem() is SchematicItem;
    }

    internal DeployerHand Hand { get; } = new();
    internal int Pause { get; set; }
    internal bool HoldsBlueprint { get; }
    internal MovedPrinter Printer { get; }

    internal static MovedDeployer Of(ActorContext context)
    {
        if (context.Scratch is MovedDeployer current)
            return current;
        var deployer = new MovedDeployer(context.Block);
        context.Scratch = deployer;
        return deployer;
    }

    internal static DeployerMode GetMode(CompoundTag data) => (DeployerMode)data.GetByte(DeployerBlockEntity.ModeTag);

    internal static void SetMode(CompoundTag data, DeployerMode mode)
    {
        data.PutByte(DeployerBlockEntity.ModeTag, (byte)mode);
    }

    internal void TakeItem(ActorContext context)
    {
        if (Hand.Held.IsEmpty())
            Hand.Held = ItemStorages.Take(context.Contraption.Storage.AllItems, 1, true, _isWanted);
    }

    internal void PutAway(ActorContext context)
    {
        foreach (ItemInstance extra in Hand.Extra)
            ActorItems.Collect(context, extra);
        Hand.Extra.Clear();
        for (uint slot = 0; slot < _inventory.GetContainerSize(); slot++)
        {
            ItemInstance stack = _inventory.GetItem(slot);
            if (stack.IsEmpty())
                continue;
            _inventory.SetItem(slot, ItemInstance.Empty);
            ActorItems.Collect(context, stack);
        }

        if (Hand.Held.IsEmpty() || _filter.Accepts(Hand.Held))
            return;
        ItemInstance held = Hand.Held;
        Hand.Held = ItemInstance.Empty;
        ActorItems.Collect(context, held);
    }

    internal void Write()
    {
        _inventory.Held = Hand.Held;
        _block.Data.Put(DeployerBlockEntity.InventoryTag, _inventory.Save());
        _inventory.Held = ItemInstance.Empty;
    }
}
