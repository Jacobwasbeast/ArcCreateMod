namespace ArcCreate.Settings.Server;

internal static class FluidSettings
{
    internal static ServerNumber TankBuckets { get; } = new("fluids.fluidTankCapacity", 8, 1, 1024);
    internal static ServerNumber TallestTank { get; } = new("fluids.fluidTankMaxHeight", 32, 1, 256);
    internal static ServerNumber PumpRange { get; } = new("fluids.mechanicalPumpRange", 16, 1, 256);
    internal static ServerNumber HoseRange { get; } = new("fluids.hosePulleyRange", 128, 1, 256);
    internal static ServerNumber EndlessBlocks { get; } = new("fluids.hosePulleyBlockThreshold", 10000, -1, 100000);

    internal static IServerSetting[] All { get; } =
    {
        TankBuckets, TallestTank, PumpRange, HoseRange, EndlessBlocks
    };
}
