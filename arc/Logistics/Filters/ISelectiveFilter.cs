using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

public interface ISelectiveFilter : IFiltered
{
    bool AllowsFilter(ItemInstance item);
}
