using ArcCreate.Logistics.Filters;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Crates;

internal sealed class CrateContainer : CountedInventory, IWorldlyContainer
{
    private static readonly int[] s_slots = { 0, 1 };

    private readonly ItemFilter _filter;

    internal CrateContainer(ItemFilter filter) : base("block.create.creative_crate", EndlessStock.Slots)
    {
        _filter = filter;
    }

    public int[] GetSlotsForFace(Direction face) => s_slots;

    public bool CanPlaceItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public bool CanTakeItemThroughFace(int slot, ItemInstance item, Direction face) => true;

    public override void SetChanged()
    {
        EndlessStock.Fill(Items, _filter.Item);
        base.SetChanged();
    }
}
