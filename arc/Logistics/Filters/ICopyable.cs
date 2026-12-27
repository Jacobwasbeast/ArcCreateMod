using ConsolesForever.Items;

namespace ArcCreate.Logistics.Filters;

internal interface ICopyable
{
    bool IsSet(ItemInstance item);
}
