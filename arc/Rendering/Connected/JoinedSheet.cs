namespace ArcCreate.Rendering.Connected;

internal sealed class JoinedSheet
{
    private const string Folder = CreateMod.Id + ":block/";
    private const string Suffix = "_connected";

    internal JoinedSheet(TileLayout layout, string plain) : this(layout, plain, plain)
    {
    }

    internal JoinedSheet(TileLayout layout, string plain, string joined)
    {
        Layout = layout;
        Plain = Folder + plain;
        Joined = Folder + joined + Suffix;
    }

    internal TileLayout Layout { get; }
    internal string Plain { get; }
    internal string Joined { get; }
}
