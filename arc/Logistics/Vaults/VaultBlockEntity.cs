using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Multiblocks;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Logistics.Vaults;

public sealed class VaultBlockEntity : MultiblockEntity, IBlockEntityClientSerializable, ITickable
{
    private const string SignalTag = "Signal";
    private const int LengthPerWidth = 3;
    private const int UnknownSignal = -1;

    private readonly CountedInventory _inventory;
    private VaultContents _contents;
    private List<ItemInstance> _overflow = new();
    private bool _changed;
    private bool _signalChanged = true;
    private bool _needsSync = true;

    public VaultBlockEntity()
    {
        _inventory = new CountedInventory(VaultBlock.ContainerName, LogisticsSettings.VaultSlots.Value, MarkChanged);
    }

    internal VaultBlockEntity Controller => (VaultBlockEntity)FindController();
    internal int Signal { get; private set; } = UnknownSignal;
    internal bool IsLarge => Width == MaxWidth;
    internal override DirectionAxis MainAxis => VaultBlock.AxisOf(State);
    internal override BlockState LooseState => State.SetValue(VaultBlock.Large, false);
    private BlockState State => Level.GetBlockState(Pos);

    internal VaultContents Contents => _contents is { IsCurrent: true } ? _contents : Gather();

    public override ulong GetType() => CreateMod.VaultType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new VaultBlockEntity();
        Clone(copy);
        return copy;
    }

    internal override int GetMaxLength(int width) => width * LengthPerWidth;

    internal override void Arrange()
    {
        DirectionAxis axis = MainAxis;
        for (int along = 0; along < Length; along++)
            for (int first = 0; first < Width; first++)
                for (int second = 0; second < Width; second++)
                    Arrange(Locate(Pos, axis, along, first, second));
    }

    internal void DropContents()
    {
        Containers.DropContents(Level, Pos, _inventory);
        foreach (ItemInstance stack in _overflow)
            Containers.DropItemStack(Level, Pos.X, Pos.Y, Pos.Z, stack);
        _overflow.Clear();
    }

    internal void Unload() => _contents?.Retire();

    public override void Tick()
    {
        if (Level.IsClientSide)
            return;
        Assemble();
        if (_changed)
        {
            _changed = false;
            if (_overflow.Count > 0 && VaultOverflow.Refill(_inventory.Items, _overflow))
                _inventory.SetChanged();
            Level.BlockEntityChanged(Pos, this);
        }

        if (_needsSync)
        {
            _needsSync = false;
            this.Sync();
        }

        if (_signalChanged)
            PublishSignal();
    }

    protected override void OnReshaped()
    {
        _contents?.Retire();
        _contents = null;
        Signal = UnknownSignal;
        _changed = true;
        _signalChanged = true;
        _needsSync = true;
    }

    private void Arrange(BlockPos pos)
    {
        BlockState state = Level.GetBlockState(pos);
        if (!VaultBlock.IsVault(state))
            return;
        BlockState arranged = state.SetValue(VaultBlock.Large, IsLarge);
        if (arranged != state)
            Level.SetBlock(pos, arranged, Block.UpdateClients, false);
    }

    private VaultContents Gather()
    {
        DirectionAxis axis = MainAxis;
        var parts = new List<VaultBlockEntity>(Size);
        var inventories = new List<CountedInventory>(Size);
        for (int along = 0; along < Length; along++)
            for (int first = 0; first < Width; first++)
                for (int second = 0; second < Width; second++)
                    if (PartAt(Locate(Pos, axis, along, first, second)) is VaultBlockEntity part)
                    {
                        parts.Add(part);
                        inventories.Add(part._inventory);
                    }

        var contents = new VaultContents(inventories, parts.Count == Size);
        foreach (VaultBlockEntity part in parts)
            part._contents = contents;
        return contents;
    }

    private void MarkChanged()
    {
        _changed = true;
        _signalChanged = true;
    }

    private void PublishSignal()
    {
        _signalChanged = false;
        if (!IsController)
        {
            if (Controller is { } controller)
                controller._signalChanged = true;
            return;
        }

        int signal = Contents.Signal;
        if (signal == Signal)
            return;
        Signal = signal;
        UpdateSignals();
    }

    public void FromClientTag(CompoundTag tag) => ReadShape(tag);

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        WriteShape(tag);
        return tag;
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        _overflow = VaultOverflow.Load(tag, _inventory.Items);
        Signal = tag.GetInt(SignalTag);
        _changed = _overflow.Count > 0;
        _signalChanged = Signal == UnknownSignal;
        _needsSync = false;
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        ContainerHelper.SaveAllItems(tag, _inventory.Items);
        VaultOverflow.Save(tag, _overflow);
        tag.PutInt(SignalTag, Signal);
        return tag;
    }
}
