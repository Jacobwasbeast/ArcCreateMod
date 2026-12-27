using ArcCreate.Stock.Tickers;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Schedules;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Equipment.Hats;

internal static class EntityHats
{
    internal static Hat Choose(LivingEntity entity)
    {
        if (!entity.IsPassenger() || !entity.GetItemSlot(EquipmentSlot.Head).IsEmpty())
            return Hat.None;
        if (IsConductor(entity))
            return Hat.Conductor;
        return StockKeepers.FindTicker(entity) == null ? Hat.None : Hat.Keeper;
    }

    private static bool IsConductor(LivingEntity entity)
    {
        return Conductors.FindSides(entity) is { IsAny: true } &&
               (entity is Player || ((CarriageEntity)entity.GetVehicle()).IsScheduled);
    }
}
