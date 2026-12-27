using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Tunnels;

internal sealed class BrassTunnelContainer : SimpleContainer, IWorldlyContainer
{
    private static readonly int[] s_slots = { 0 };

    private readonly BrassTunnelBlockEntity _tunnel;

    internal BrassTunnelContainer(BrassTunnelBlockEntity tunnel)
        : base("block.create.brass_tunnel", "", false, s_slots.Length)
    {
        _tunnel = tunnel;
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public override bool IsEmpty() => _tunnel.Held.IsEmpty();

    public override ItemInstance GetItem(uint slot) => _tunnel.Held;

    public override ItemInstance RemoveItem(uint slot, int count) => ItemInstance.Empty;

    public override ItemInstance RemoveItemNoUpdate(int slot) => ItemInstance.Empty;

    public override void SetItem(uint slot, ItemInstance item) => _tunnel.Hold(item, null);

    public override void SetChanged()
    {
    }

    public override bool CanPlaceItem(int slot, ItemInstance item) => _tunnel.CanTake;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => _tunnel.CanTake;

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => false;

    public override void ClearContent() => _tunnel.Hold(ItemInstance.Empty, null);
}
