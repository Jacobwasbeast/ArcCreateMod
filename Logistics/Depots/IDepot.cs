using ArcCreate.Belts;
using ArcCreate.Fans;

namespace ArcCreate.Logistics.Depots;

internal interface IDepot : IBeltTarget, IAirTarget, IItemCarrier
{
    DepotItems Items { get; }
}
