namespace ArcCreate.Settings.Server;

internal static class ContraptionSettings
{
    internal static ServerNumber MostBlocks { get; } = new("contraptions.maxBlocksMoved", 2048, 1, 65536);
    internal static ServerNumber ChassisReach { get; } = new("contraptions.maxChassisRange", 16, 1, 128);
    internal static ServerNumber MostPoles { get; } = new("contraptions.maxPistonPoles", 64, 1, 256);
    internal static ServerNumber LongestRope { get; } = new("contraptions.maxRopeLength", 384, 1, 384);
    internal static ServerNumber LongestCoupling { get; } = new("contraptions.maxCartCouplingLength", 32, 1, 128);
    internal static ServerNumber RollerDepth { get; } = new("contraptions.rollerFillDepth", 12, 1, 128);

    internal static IServerSetting[] All { get; } =
    {
        MostBlocks, ChassisReach, MostPoles, LongestRope, LongestCoupling, RollerDepth
    };
}
