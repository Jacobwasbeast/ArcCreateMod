using Arc.Api.BlockEntities;
using Arc.Api.Util;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;

namespace ArcCreate.Packages.Ports;

public abstract class PortBlockEntity : BlockEntity, IBlockEntityClientSerializable, ITickable
{
    private const int CheckInterval = 10;
    private const string TargetTag = "Target";
    private const string AddressTag = "AddressFilter";
    private const string AcceptsTag = "AcceptsPackages";
    private const string InventoryTag = "Inventory";
    private const string OpenTag = "Open";

    private int _untilCheck;
    private bool _isChanged;

    protected PortBlockEntity()
    {
        Contents = new PortInventory(Collects, OnContentsChanged);
    }

    internal PortInventory Contents { get; }
    internal PortTarget Target { get; private set; }
    internal string Address { get; private set; } = "";
    internal bool AcceptsBoxes { get; private set; } = true;
    internal string Filter => AcceptsBoxes ? Address : null;
    protected int OpenCount { get; private set; }

    public override string GetDisplayName() => Address;

    public override void Tick()
    {
        if (Level.GetBlockState(Pos).GetBlock() is not PortBlock block)
            return;
        if (Level.IsClientSide)
        {
            TickClient();
            return;
        }

        TickServer();
        if (_untilCheck-- <= 0)
        {
            _untilCheck = CheckInterval - 1;
            Target?.Attach(this);
            Check();
        }

        if (!_isChanged)
            return;
        _isChanged = false;
        MarkChanged();
        Level.UpdateNeighbourForOutputSignal(Pos, block);
    }

    internal bool Collects(ItemInstance box) => Filter is { } filter && PackageAddress.Matches(box, filter);

    internal void Aim(PortTarget target)
    {
        Target?.Detach(this);
        target.SetUp(this);
        Target = target;
        MarkChanged();
    }

    internal void Configure(string address, bool acceptsBoxes)
    {
        if (address == Address && acceptsBoxes == AcceptsBoxes)
            return;
        Target?.Detach(this);
        Address = address;
        AcceptsBoxes = acceptsBoxes;
        Target?.Attach(this);
        MarkChanged();
    }

    internal void CountOpening(int change)
    {
        OpenCount += change;
        this.Sync();
    }

    internal void MarkChanged()
    {
        Level.BlockEntityChanged(Pos, this);
        this.Sync();
    }

    internal virtual void Dismantle()
    {
        Target?.Detach(this);
        for (uint slot = 0; slot < PortInventory.Slots; slot++)
            Drop(Contents.GetItem(slot));
        Contents.ClearContent();
    }

    public override void Load(CompoundTag tag)
    {
        base.Load(tag);
        LoadSettings(tag);
        for (uint slot = 0; slot < PortInventory.Slots; slot++)
            Contents.Items.Set(slot, ItemInstance.Empty);
        ContainerHelper.LoadAllItems(tag.GetCompound(InventoryTag), Contents.Items);
    }

    public override CompoundTag Save(CompoundTag tag)
    {
        base.Save(tag);
        SaveSettings(tag);
        tag.Put(InventoryTag, ContainerHelper.SaveAllItems(new CompoundTag(), Contents.Items));
        return tag;
    }

    public virtual void FromClientTag(CompoundTag tag)
    {
        LoadSettings(tag);
        OpenCount = tag.GetInt(OpenTag);
    }

    public virtual CompoundTag ToClientTag(CompoundTag tag)
    {
        SaveSettings(tag);
        tag.PutInt(OpenTag, OpenCount);
        return tag;
    }

    protected virtual void OnContentsChanged() => _isChanged = true;

    protected virtual void Check()
    {
    }

    protected abstract void TickClient();

    protected abstract void TickServer();

    protected void Drop(ItemInstance box)
    {
        if (!box.IsEmpty())
            ConsolesForever.Blocks.Block.PopResource(Level, Pos, box);
    }

    private void LoadSettings(CompoundTag tag)
    {
        Target = tag.Contains(TargetTag) ? PortTargets.Load(tag.GetCompound(TargetTag)) : null;
        Address = tag.GetString(AddressTag);
        AcceptsBoxes = tag.GetBoolean(AcceptsTag);
    }

    private void SaveSettings(CompoundTag tag)
    {
        if (Target != null)
            tag.Put(TargetTag, Target.Save(new CompoundTag()));
        tag.PutString(AddressTag, Address);
        tag.PutBoolean(AcceptsTag, AcceptsBoxes);
    }
}
