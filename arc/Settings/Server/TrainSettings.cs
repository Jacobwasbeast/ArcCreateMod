using ArcCreate.Trains.Running;

namespace ArcCreate.Settings.Server;

internal static class TrainSettings
{
    internal static ServerSwitch HurtsMobs { get; } = new("trains.trainsCauseDamage", true);
    internal static ServerNumber LongestTurn { get; } = new("trains.maxTrackPlacementLength", 32, 16, 128);
    internal static ServerNumber LongestTrain { get; } = new("trains.maxAssemblyLength", 128, 5, 512);
    internal static ServerNumber MostBogeys { get; } = new("trains.maxBogeyCount", 20, 1, 200);
    internal static ServerAmount DrivenShare { get; } = new("trains.manualTrainSpeedModifier", 0.75f, 0.0f, 10.0f);
    internal static ServerAmount TopSpeed { get; } = new("trains.trainTopSpeed", 28.0f, 0.0f, 1000.0f);
    internal static ServerAmount TurningSpeed { get; } = new("trains.trainTurningTopSpeed", 14.0f, 0.0f, 1000.0f);
    internal static ServerAmount Acceleration { get; } = new("trains.trainAcceleration", 3.0f, 0.01f, 1000.0f);
    internal static ServerAmount PoweredTopSpeed { get; } = new("trains.poweredTrainTopSpeed", 40.0f, 0.0f, 1000.0f);
    internal static ServerAmount PoweredTurningSpeed { get; } =
        new("trains.poweredTrainTurningTopSpeed", 20.0f, 0.0f, 1000.0f);
    internal static ServerAmount PoweredAcceleration { get; } =
        new("trains.poweredTrainAcceleration", 3.0f, 0.01f, 1000.0f);

    internal static TrainPace Unpowered => new(TopSpeed.Value, TurningSpeed.Value, Acceleration.Value);

    internal static TrainPace Powered =>
        new(PoweredTopSpeed.Value, PoweredTurningSpeed.Value, PoweredAcceleration.Value);

    internal static IServerSetting[] All { get; } =
    {
        HurtsMobs, LongestTurn, LongestTrain, MostBogeys, DrivenShare, TopSpeed, TurningSpeed, Acceleration,
        PoweredTopSpeed, PoweredTurningSpeed, PoweredAcceleration
    };
}
