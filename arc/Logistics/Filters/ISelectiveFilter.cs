using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal interface ISelectiveFilter : IFiltered
{
    bool AllowsFilter(ItemInstance item);
}
