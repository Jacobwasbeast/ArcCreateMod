using Arc.Api.BlockEntities;
using ConsolesForever.Core;

namespace ArcCreate.Logistics.Filters;

internal interface IFiltered : IBlockEntityClientSerializable
{
    FilterSlot? FindFilterSlot(Direction side);

    ItemFilter FindFilter(Direction side);

    void OnFilterChanged();
}
