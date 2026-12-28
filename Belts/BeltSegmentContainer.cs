using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Belts;

internal sealed class BeltSegmentContainer : SimpleContainer, IWorldlyContainer
{
    private const int InSlot = 0;
    private const int OutSlot = 1;
    private static readonly int[] s_slots = { InSlot, OutSlot };

    private readonly BeltBlockEntity _segment;
    private BeltItem _taking;

    internal BeltSegmentContainer(BeltBlockEntity segment) : base("block.create.belt", "", false, s_slots.Length)
    {
        _segment = segment;
    }

    private BeltItem Passing => _segment.Controller?.Items.FindAt(_segment.Index);

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public override bool IsEmpty() => Passing == null;

    public override ItemInstance GetItem(uint slot)
    {
        if (slot != OutSlot)
            return ItemInstance.Empty;
        _taking = Passing;
        return _taking?.Stack ?? ItemInstance.Empty;
    }

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        ItemInstance passing = GetItem(slot);
        return passing.IsEmpty() ? passing : passing.Split(count);
    }

    public override ItemInstance RemoveItemNoUpdate(int slot) => RemoveItem((uint)slot, GetItem((uint)slot).GetCount());

    public override void SetItem(uint slot, ItemInstance item)
    {
        if (slot == InSlot && !item.IsEmpty())
            _segment.Controller?.Items.Drop(_segment.Index, item);
        else if (slot == OutSlot && _taking != null)
            _taking.Stack = item;
    }

    public override void SetChanged() => _segment.Controller?.MarkItemsChanged();

    public override bool CanPlaceItem(int slot, ItemInstance item)
    {
        return slot == InSlot && _segment.Controller is { } belt && belt.Items.CanInsert(_segment.Index, Direction.UP);
    }

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => slot == OutSlot;

    public override void ClearContent()
    {
    }
}
