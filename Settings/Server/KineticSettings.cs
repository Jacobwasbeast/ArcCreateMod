namespace ArcCreate.Settings.Server;

internal static class KineticSettings
{
    internal static ServerNumber LongestBelt { get; } = new("kinetics.maxBeltLength", 20, 5, 128);
    internal static ServerNumber LongestChain { get; } = new("kinetics.maxChainConveyorLength", 32, 5, 128);
    internal static ServerNumber MostChains { get; } = new("kinetics.maxChainConveyorConnections", 4, 1, 16);
    internal static ServerNumber CrushingDamage { get; } = new("kinetics.crushingDamage", 4, 0, 1000);
    internal static ServerNumber FastestSpeed { get; } = new("kinetics.maxRotationSpeed", 256, 64, 4096);
    internal static ServerAmount CrankHunger { get; } = new("kinetics.crankHungerMultiplier", 0.01f, 0.0f, 1.0f);
    internal static ServerNumber CheckInterval { get; } = new("kinetics.kineticValidationFrequency", 60, 5, 1200);
    internal static ServerNumber FewestSails { get; } = new("kinetics.minimumWindmillSails", 8, 0, 2048);
    internal static ServerNumber SailsPerSpeed { get; } = new("kinetics.windmillSailsPerRPM", 8, 1, 2048);
    internal static ServerNumber FarthestLaunch { get; } = new("kinetics.maxEjectorDistance", 32, 0, 128);
    internal static ServerNumber LaunchScanInterval { get; } = new("kinetics.ejectorScanInterval", 120, 10, 1200);
    internal static ServerNumber FanPush { get; } = new("kinetics.fanPushDistance", 20, 5, 128);
    internal static ServerNumber FanPull { get; } = new("kinetics.fanPullDistance", 20, 5, 128);
    internal static ServerNumber FanCheckInterval { get; } = new("kinetics.fanBlockCheckRate", 30, 10, 1200);
    internal static ServerNumber FanFullSpeed { get; } = new("kinetics.fanRotationArgmax", 256, 64, 4096);
    internal static ServerNumber FanTreatmentTicks { get; } = new("kinetics.fanProcessingTime", 150, 0, 72000);
    internal static ServerAmount MediumSpeed { get; } = new("kinetics.mediumSpeed", 30.0f, 0.0f, 4096.0f);
    internal static ServerAmount FastSpeed { get; } = new("kinetics.fastSpeed", 100.0f, 0.0f, 65535.0f);

    internal static IServerSetting[] All { get; } =
    {
        LongestBelt, LongestChain, MostChains, CrushingDamage, FastestSpeed, CrankHunger, CheckInterval, FewestSails,
        SailsPerSpeed, FarthestLaunch, LaunchScanInterval, FanPush, FanPull, FanCheckInterval, FanFullSpeed,
        FanTreatmentTicks, MediumSpeed, FastSpeed
    };
}
