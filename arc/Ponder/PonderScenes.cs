using System;
using ArcCreate.Ponder.Scenes;
using ConsolesForever.Items;

namespace ArcCreate.Ponder;

internal static class PonderScenes
{
    internal static void Register()
    {
        RegisterKinetics();
    }

    private static void RegisterKinetics()
    {
        PonderBook.For("shaft").Add("shaft/relay", KineticsScenes.ShaftAsRelay);
        PonderBook.For("shaft", "andesite_encased_shaft", "brass_encased_shaft")
            .Add("shaft/encasing", KineticsScenes.ShaftsCanBeEncased);
        PonderBook.For("cogwheel")
            .Add("cog/small", KineticsScenes.CogAsRelay)
            .Add("cog/speedup", KineticsScenes.CogsSpeedUp)
            .Add("cog/encasing", KineticsScenes.CogwheelsCanBeEncased);
        PonderBook.For("large_cogwheel")
            .Add("cog/speedup", KineticsScenes.CogsSpeedUp)
            .Add("cog/large", KineticsScenes.LargeCogAsRelay)
            .Add("cog/encasing", KineticsScenes.CogwheelsCanBeEncased);
        PonderBook.For("andesite_casing", "brass_casing").Add("shaft/encasing", KineticsScenes.ShaftsCanBeEncased);
        PonderBook.For("gearbox", "vertical_gearbox").Add("gearbox", KineticsScenes.Gearbox);
        PonderBook.For("clutch").Add("clutch", KineticsScenes.Clutch);
        PonderBook.For("gearshift").Add("gearshift", KineticsScenes.Gearshift);
        PonderBook.For("sequenced_gearshift").Add("sequenced_gearshift", KineticsScenes.SequencedGearshift);
        PonderBook.For("creative_motor")
            .Add("creative_motor", KineticsScenes.CreativeMotor)
            .Add("creative_motor_mojang", KineticsScenes.CreativeMotorMojang);
        PonderBook.For("water_wheel").Add("water_wheel", KineticsScenes.WaterWheel);
        PonderBook.For("large_water_wheel").Add("large_water_wheel", KineticsScenes.LargeWaterWheel);
        PonderBook.For("hand_crank").Add("hand_crank", KineticsScenes.HandCrank);
        PonderBook.For("copper_valve_handle").Add("valve_handle", KineticsScenes.ValveHandle);
        PonderBook.For(Dyed("valve_handle")).Add("valve_handle", KineticsScenes.ValveHandle);
        PonderBook.For("encased_chain_drive").Add("chain_drive/relay", ChainDriveScenes.ChainDriveAsRelay);
        PonderBook.For("encased_chain_drive", "adjustable_chain_gearshift")
            .Add("chain_drive/gearshift", ChainDriveScenes.AdjustableChainGearshift);
        PonderBook.For("rotation_speed_controller").Add("speed_controller", KineticsScenes.SpeedController);
        PonderBook.For("speedometer").Add("gauges", KineticsScenes.Speedometer);
        PonderBook.For("stressometer").Add("gauges", KineticsScenes.Stressometer);
    }

    private static string[] Dyed(string name)
    {
        return Array.ConvertAll(DyeColor.ByBlockData, color => color.GetJavaName() + "_" + name);
    }
}
