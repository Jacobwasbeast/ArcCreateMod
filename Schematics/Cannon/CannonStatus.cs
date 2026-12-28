namespace ArcCreate.Schematics.Cannon;

internal static class CannonStatus
{
    internal const string Idle = "idle";
    internal const string Ready = "ready";
    internal const string Running = "running";
    internal const string Paused = "paused";
    internal const string Stopped = "stopped";
    internal const string Searching = "searching";
    internal const string Skipping = "skipping";
    internal const string Placing = "placing";
    internal const string Clearing = "clearing";
    internal const string Finished = "finished";
    internal const string Missing = "missingBlock";
    internal const string NotLoaded = "targetNotLoaded";
    internal const string NoFuel = "noGunpowder";
    internal const string Invalid = "schematicInvalid";
    internal const string NotPlaced = "schematicNotPlaced";
    internal const string Expired = "schematicExpired";
    internal const string OutsideRange = "targetOutsideRange";
}
