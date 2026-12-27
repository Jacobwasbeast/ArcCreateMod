using ArcCreate.Equipment.Backtanks;
using ArcCreate.Equipment.Cannons;
using ArcCreate.Equipment.Diving;
using ArcCreate.Equipment.Grips;

namespace ArcCreate.Equipment;

internal static class CreateEquipment
{
    internal static void Register()
    {
        CreateBacktanks.Register();
        CreateDiving.Register();
        ExtendoGripItem.Register();
        CreateCannons.Register();
    }
}
