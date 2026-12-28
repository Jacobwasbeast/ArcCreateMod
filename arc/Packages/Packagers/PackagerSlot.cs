using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Packages.Packagers;

internal sealed class PackagerSlot : SimpleContainer, IWorldlyContainer
{
    private static readonly int[] s_slots = { 0 };

    private readonly PackagerBlockEntity _packager;
    private ItemInstance _handedOut = ItemInstance.Empty;
    private long _handedOutAt;

    internal PackagerSlot(PackagerBlockEntity packager) : base("block.create.packager", "", false, s_slots.Length)
    {
        _packager = packager;
    }

    public override int GetMaxStackSize() => 1;

    public override bool IsEmpty() => _packager.Box.IsEmpty();

    public override ItemInstance GetItem(uint slot) => _packager.Box;

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        if (count <= 0 || !_packager.CanTakeBox)
            return ItemInstance.Empty;
        ItemInstance box = _packager.TakeBox();
        _handedOut = box.Copy();
        _handedOutAt = _packager.Level.GetGameTime();
        return box;
    }

    public override ItemInstance RemoveItemNoUpdate(int slot) => _packager.TakeBox();

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (item.IsEmpty())
            _packager.TakeBox();
        else if (IsReturned(item))
            _packager.ReturnBox(item.Copy());
        else
            _packager.Receive(item.Copy());
        _handedOut = ItemInstance.Empty;
    }

    public override void SetChanged()
    {
    }

    public override bool CanPlaceItem(int slot, ItemInstance item) => _packager.CanReceive(item);

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => _packager.CanTakeBox;

    public override void ClearContent() => _packager.TakeBox();

    private bool IsReturned(ItemInstance item)
    {
        return !_handedOut.IsEmpty() && _packager.Box.IsEmpty() &&
               _handedOutAt == _packager.Level.GetGameTime() && ItemInstance.Matches(_handedOut, item, true);
    }
}
