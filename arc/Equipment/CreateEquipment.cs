using ArcCreate.Equipment.Backtanks;
using ArcCreate.Equipment.Blueprints;
using ArcCreate.Equipment.Cannons;
using ArcCreate.Equipment.Cardboard;
using ArcCreate.Equipment.Clipboards;
using ArcCreate.Equipment.Diving;
using ArcCreate.Equipment.Goggles;
using ArcCreate.Equipment.Grips;
using ArcCreate.Equipment.Growing;
using ArcCreate.Equipment.Symmetry;
using ArcCreate.Equipment.Toolboxes;
using ArcCreate.Equipment.Worldshaping;

namespace ArcCreate.Equipment;

internal static class CreateEquipment
{
    internal static void Register()
    {
        CreateBacktanks.Register();
        CreateDiving.Register();
        ExtendoGripItem.Register();
        CreateCannons.Register();
        TreeFertilizerItem.Register();
        CreateCardboardGear.Register();
        SymmetryWandItem.Register();
        WorldshaperItem.Register();
        CreateToolboxes.Register();
        CreateClipboards.Register();
        CreateBlueprints.Register();
        GogglesItem.Register();
    }
}
