namespace ArcCreate.Settings.Server;

internal static class EquipmentSettings
{
    internal static ServerNumber SymmetryRange { get; } = new("equipment.maxSymmetryWandRange", 50, 10, 256);
    internal static ServerNumber AssistRange { get; } = new("equipment.placementAssistRange", 12, 3, 64);
    internal static ServerNumber ToolboxRange { get; } = new("equipment.toolboxRange", 10, 1, 64);
    internal static ServerNumber BacktankAir { get; } = new("equipment.airInBacktank", 900, 1, 72000);
    internal static ServerNumber AirPerLevel { get; } = new("equipment.enchantedBacktankCapacity", 300, 1, 72000);
    internal static ServerNumber GripActions { get; } = new("equipment.maxExtendoGripActions", 1000, 0, 72000);
    internal static ServerNumber CannonShots { get; } = new("equipment.maxPotatoCannonShots", 200, 0, 72000);

    internal static IServerSetting[] All { get; } =
    {
        SymmetryRange, AssistRange, ToolboxRange, BacktankAir, AirPerLevel, GripActions, CannonShots
    };
}
