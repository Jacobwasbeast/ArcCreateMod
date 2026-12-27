using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Menus.Slots;

namespace ArcCreate.Schematics.Stations;

internal sealed class StationSlot : Slot
{
    private readonly StationBlockEntity _station;

    internal StationSlot(StationBlockEntity station, IContainer items, int slot) : base(items, slot, 0, 0)
    {
        _station = station;
    }

    public override bool MayPlace(ItemInstance item) => _station.CanPlaceItem(ContainerSlot, item);

    public override bool MayPickup(Player player) => _station.CanTakeItem(ContainerSlot);
}
