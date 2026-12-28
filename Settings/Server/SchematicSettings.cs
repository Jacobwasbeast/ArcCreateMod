namespace ArcCreate.Settings.Server;

internal static class SchematicSettings
{
    internal static ServerNumber MostKept { get; } = new("schematics.maxSchematics", 10, 1, 256);
    internal static ServerNumber LargestKilobytes { get; } = new("schematics.maxTotalSchematicSize", 256, 16, 4096);
    internal static ServerNumber ShotDelay { get; } = new("schematics.schematicannonDelay", 10, 1, 1200);
    internal static ServerNumber ShotsPerGunpowder { get; } =
        new("schematics.schematicannonShotsPerGunpowder", 400, 1, 72000);

    internal static IServerSetting[] All { get; } =
    {
        MostKept, LargestKilobytes, ShotDelay, ShotsPerGunpowder
    };
}
