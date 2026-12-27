namespace ArcCreate.Equipment.Worldshaping;

internal sealed class ShaperPlacement
{
    private ShaperPlacement(string id)
    {
        Id = id;
        NameKey = "create.gui.terrainzapper.placement." + id;
    }

    internal static ShaperPlacement Merged { get; } = new("merged");
    internal static ShaperPlacement Attached { get; } = new("attached");
    internal static ShaperPlacement Inserted { get; } = new("inserted");
    internal static ShaperPlacement[] All { get; } = { Merged, Attached, Inserted };

    internal string Id { get; }
    internal string NameKey { get; }

    internal static ShaperPlacement Find(string id)
    {
        foreach (ShaperPlacement placement in All)
            if (placement.Id == id)
                return placement;
        return null;
    }
}
