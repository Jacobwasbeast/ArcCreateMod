namespace ArcCreate.Settings.Server;

internal static class TerrainSettings
{
    internal static ServerSwitch IsDisabled { get; } = new("worldgen.disableWorldGen", false);

    internal static IServerSetting[] All { get; } =
    {
        IsDisabled
    };
}
