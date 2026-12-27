using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Chutes;

internal sealed class ChuteContainer : SimpleContainer, IWorldlyContainer
{
    private static readonly int[] s_slots = { 0 };

    private readonly ChuteBlockEntity _chute;

    internal ChuteContainer(ChuteBlockEntity chute) : base("block.create.chute", "", false, s_slots.Length)
    {
        _chute = chute;
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public override bool IsEmpty() => _chute.Item.IsEmpty();

    public override ItemInstance GetItem(uint slot) => _chute.Item;

    public override ItemInstance RemoveItem(uint slot, int count)
    {
        ItemInstance taken = _chute.Item.Split(count);
        _chute.SetItem(_chute.Item);
        return taken;
    }

    public override ItemInstance RemoveItemNoUpdate(int slot) => RemoveItem((uint)slot, _chute.Item.GetCount());

    public override void SetItem(uint slot, ItemInstance item) => _chute.SetItem(item);

    public override bool CanPlaceItem(int slot, ItemInstance item) => _chute.Accepts(item);

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => CanPlaceItem(slot, item);

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public override void ClearContent()
    {
    }
}
