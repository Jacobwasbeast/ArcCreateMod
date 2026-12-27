using ArcCreate.Logistics.Depots;
using ArcCreate.Trains.Schedules;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Items;

namespace ArcCreate.Trains.Stations;

internal sealed class ScheduleShelf : DepotItems
{
    internal ScheduleShelf(BlockEntity entity) : base(entity)
    {
    }

    protected override bool Accepts(ItemInstance stack) => stack.GetItem() is ScheduleItem;
}
