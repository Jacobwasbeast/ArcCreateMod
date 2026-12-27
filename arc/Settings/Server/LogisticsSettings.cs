namespace ArcCreate.Settings.Server;

internal static class LogisticsSettings
{
    internal static ServerNumber ExtractionInterval { get; } = new("logistics.defaultExtractionTimer", 8, 1, 1200);
    internal static ServerNumber InterfaceTimeout { get; } = new("logistics.psiTimeout", 60, 1, 1200);
    internal static ServerNumber ArmRange { get; } = new("logistics.mechanicalArmRange", 5, 1, 32);
    internal static ServerNumber PortRange { get; } = new("logistics.packagePortRange", 5, 1, 32);
    internal static ServerNumber LinkRange { get; } = new("logistics.linkRange", 256, 1, 30000);
    internal static ServerNumber DisplayLinkRange { get; } = new("logistics.displayLinkRange", 64, 1, 512);
    internal static ServerNumber VaultSlots { get; } = new("logistics.vaultCapacity", 20, 1, 256);
    internal static ServerNumber ConveyorPackages { get; } = new("logistics.chainConveyorCapacity", 20, 1, 256);
    internal static ServerNumber TunnelInterval { get; } = new("logistics.brassTunnelTimer", 10, 1, 10);
    internal static ServerNumber GaugeInterval { get; } = new("logistics.factoryGaugeTimer", 100, 5, 72000);

    internal static IServerSetting[] All { get; } =
    {
        ExtractionInterval, InterfaceTimeout, ArmRange, PortRange, LinkRange, DisplayLinkRange, VaultSlots,
        ConveyorPackages, TunnelInterval, GaugeInterval
    };
}
