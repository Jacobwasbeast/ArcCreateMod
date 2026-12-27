using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Packages.Packagers;

internal sealed class PackagerSlot : SimpleContainer, IWorldlyContainer
{
    private static readonly int[] s_slots = { 0 };

    private readonly PackagerBlockEntity _packager;

    internal PackagerSlot(PackagerBlockEntity packager) : base("block.create.packager", "", false, s_slots.Length)
    {
        _packager = packager;
    }

    public override int GetMaxStackSize() => 1;

    public override bool IsEmpty() => _packager.Box.IsEmpty();

    public override ItemInstance GetItem(uint slot) => _packager.Box;

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        return count <= 0 || !_packager.CanTakeBox ? ItemInstance.Empty : _packager.TakeBox();
    }

    public override ItemInstance RemoveItemNoUpdate(int slot) => _packager.TakeBox();

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (item.IsEmpty())
            _packager.TakeBox();
        else
            _packager.Receive(item.Copy());
    }

    public override void SetChanged()
    {
    }

    public override bool CanPlaceItem(int slot, ItemInstance item) => _packager.CanReceive(item);

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => _packager.CanTakeBox;

    public override void ClearContent() => _packager.TakeBox();
}
