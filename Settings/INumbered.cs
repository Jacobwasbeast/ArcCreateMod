using Arc.Api.BlockEntities;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Core;

namespace ArcCreate.Settings;

internal interface INumbered : IBlockEntityClientSerializable
{
    NumberSetting Number { get; }

    bool NeedsWrench { get; }

    FilterSlot? FindNumberSlot(Direction side);

    void OnNumberChanged();
}
