using System.Collections.Generic;
using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ArcCreate.Worlds;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus;
using ConsolesForever.Nbt;

namespace ArcCreate.Equipment.Toolboxes;

public sealed class ToolboxBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable
{
    private const string InventoryTag = "Inventory";
    private const string NameTag = "CustomName";
    private const string OpenTag = "Open";

    private readonly List<ToolboxUser> _users = new();
    private int _openCount;
    private int _signal = -1;
    private bool _isChanged;

    public ToolboxBlockEntity()
    {
        Inventory = new ToolboxInventory("block.create.toolbox", () => _isChanged = true);
    }

    internal ToolboxInventory Inventory { get; }
    internal ToolboxLid Lid { get; } = new();
    internal string CustomName { get; set; } = "";
    internal ToolboxBlock Shell => Level.GetBlockState(Pos).GetBlock() as ToolboxBlock;
    internal string DisplayName => CustomName.Length > 0 ? CustomName : new ItemInstance(Shell).GetHoverName();

    public override ulong GetType() => CreateToolboxes.ToolboxType.GetGameType();

    public override BlockEntity Clone()
    {
        var copy = new ToolboxBlockEntity();
        Clone(copy);
        return copy;
    }

    public override void Tick()
    {
        if (Level.IsClientSide)
        {
            Lid.Tick(Level, Pos, _openCount > 0);
            return;
        }

        for (int i = _users.Count - 1; i >= 0; i--)
            Serve(i);
        if (!_isChanged)
            return;
        _isChanged = false;
        Inventory.Settle();
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
        int signal = AbstractContainerMenu.GetRedstoneSignalFromContainer(Inventory);
        if (signal == _signal)
            return;
        _signal = signal;
        Level.UpdateNeighbourForOutputSignal(Pos, Shell);
    }

    internal void CountOpening(int change)
    {
        _openCount += change;
        this.Sync();
    }

    internal void Connect(Player player, int compartment, int hotbarSlot)
    {
        for (int i = 0; i < _users.Count; i++)
        {
            ToolboxUser user = _users[i];
            if (user.Player != player || user.Compartment != compartment)
                continue;
            if (user.HotbarSlot == hotbarSlot)
                return;
            Release(i, false);
            break;
        }

        _users.Add(new ToolboxUser(player, compartment, hotbarSlot));
    }

    internal void Disconnect(Player player, int compartment, int hotbarSlot, bool keepsItems)
    {
        for (int i = _users.Count - 1; i >= 0; i--)
            if (_users[i].Player == player && _users[i].Compartment == compartment)
                _users.RemoveAt(i);
        if (keepsItems)
            return;
        ItemInstance held = player.Inventory.GetItem((uint)hotbarSlot);
        int deposited = Inventory.Deposit(held, compartment, false);
        if (deposited > 0)
            ChangeCount(player, hotbarSlot, held, held.GetCount() - deposited);
    }

    internal void DisconnectAll()
    {
        while (_users.Count > 0)
            Release(_users.Count - 1, false);
    }

    public void FromClientTag(CompoundTag tag)
    {
        Read(tag);
        _openCount = tag.GetInt(OpenTag);
    }

    public CompoundTag ToClientTag(CompoundTag tag)
    {
        Write(tag);
        tag.PutInt(OpenTag, _openCount);
        return ClientTag.Fit(tag);
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        Read(tag);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        Write(tag);
        return tag;
    }

    private void Serve(int index)
    {
        ToolboxUser user = _users[index];
        if (user.Player.Removed)
        {
            _users.RemoveAt(index);
            return;
        }

        if (user.Player.Level != Level || !user.Player.IsAlive())
            return;
        ItemInstance wanted = Inventory.GetFilter(user.Compartment);
        ItemInstance held = user.Player.Inventory.GetItem((uint)user.HotbarSlot);
        if (!wanted.IsEmpty() && !Toolbelts.IsNear(user.Player, Pos))
            return;
        if (wanted.IsEmpty() || !held.IsEmpty() && !ToolboxInventory.CanShare(held, wanted))
        {
            Release(index, true);
            return;
        }

        int target = (wanted.GetMaxStackSize() + 1) / 2;
        if (held.GetCount() < target)
            Refill(index, held, target - held.GetCount());
        else if (held.GetCount() > target)
            TakeBack(index, held, held.GetCount() - target);
    }

    private void Refill(int index, ItemInstance held, int missing)
    {
        ToolboxUser user = _users[index];
        bool isOpen = IsOpenedBy(user.Player);
        ItemInstance taken = Inventory.Take(missing, user.Compartment, isOpen);
        if (taken.IsEmpty())
            return;
        if (isOpen)
            Release(index, false);
        else
            ChangeCount(user.Player, user.HotbarSlot, held.IsEmpty() ? taken : held,
                held.GetCount() + taken.GetCount());
    }

    private void TakeBack(int index, ItemInstance held, int spare)
    {
        ToolboxUser user = _users[index];
        bool isOpen = IsOpenedBy(user.Player);
        ItemInstance surplus = held.Copy();
        surplus.SetCount(spare);
        int deposited = Inventory.Deposit(surplus, user.Compartment, isOpen);
        if (deposited == 0)
            return;
        if (isOpen)
            Release(index, true);
        else
            ChangeCount(user.Player, user.HotbarSlot, held, held.GetCount() - deposited);
    }

    private void Release(int index, bool keepsItems)
    {
        ToolboxUser user = _users[index];
        _users.RemoveAt(index);
        Toolbelts.Unlink(user.Player, user.HotbarSlot, keepsItems);
    }

    private bool IsOpenedBy(Player player) => player.ContainerMenu is ToolboxMenu menu && menu.Toolbox == this;

    private static void ChangeCount(Player player, int hotbarSlot, ItemInstance kind, int count)
    {
        ItemInstance changed = ItemInstance.Empty;
        if (count > 0)
        {
            changed = kind.Copy();
            changed.SetCount(count);
        }

        player.Inventory.SetItem((uint)hotbarSlot, changed);
    }

    private void Read(CompoundTag tag)
    {
        Inventory.Load(tag.GetCompound(InventoryTag));
        CustomName = tag.GetString(NameTag);
    }

    private void Write(CompoundTag tag)
    {
        tag.Put(InventoryTag, Inventory.Save());
        if (CustomName.Length > 0)
            tag.PutString(NameTag, CustomName);
    }
}
