namespace ArcCreate.Schematics.Files;

internal static class SchematicLimits
{
    internal const int MostKept = 10;
    internal const int BytesPerKilobyte = 1000;
    internal const int LargestKilobytes = 256;
    internal const int LargestFile = LargestKilobytes * BytesPerKilobyte;
    internal const int LargestPiece = 1024;
    internal const int LargestUnpacked = 64 * 1024 * 1024;
    internal const int MostData = 8 * 1024 * 1024;
    internal const int MostCells = 128 * 128 * 128;
    internal const int LongestSide = 1024;
    internal const int MostEntities = 1024;
    internal const int LongestName = 64;
}
