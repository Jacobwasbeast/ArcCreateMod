namespace ArcCreate.Schematics.Files;

internal readonly record struct SchematicKey(string Owner, string File, int Stamp)
{
    private const uint StampStart = 2166136261;
    private const uint StampStep = 16777619;

    internal static SchematicKey Of(string owner, string file, byte[] content)
    {
        uint stamp = StampStart;
        foreach (byte value in content)
            stamp = (stamp ^ value) * StampStep;
        return new SchematicKey(owner, file, (int)stamp);
    }
}
