using ArcCreate.Logistics;
using ConsolesForever.Items;

namespace ArcCreate.Contraptions.Storage;

internal sealed class MovedItems : CountedInventory, IMovedPart
{
    private readonly ItemMount _mount;

    internal MovedItems(MovedBlock block, ItemMount mount)
        : base(block.State.GetBlock().GetDescriptionId(-1), mount.Slots)
    {
        Block = block;
        _mount = mount;
        mount.Load(block.Data, Items);
    }

    public MovedBlock Block { get; }
    public bool IsShown => _mount.IsShown;
    public bool IsChanged { get; private set; }

    public override bool CanPlaceItem(int slot, ItemInstance item) => _mount.CanPlace(Block.Data, this, slot, item);

    public override void SetChanged()
    {
        _mount.OnChanged(Block.Data, Items);
        base.SetChanged();
        IsChanged = true;
    }

    public void Write()
    {
        IsChanged = false;
        _mount.Save(Block.Data, Items);
        if (IsShown)
            _mount.Save(Block.ClientData, Items);
    }
}
