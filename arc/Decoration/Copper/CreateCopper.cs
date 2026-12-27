namespace ArcCreate.Decoration.Copper;

internal static class CreateCopper
{
    internal static CopperRoof Shingles { get; private set; }
    internal static CopperRoof Tiles { get; private set; }

    internal static void Register()
    {
        Shingles = new CopperRoof("shingle");
        Tiles = new CopperRoof("tile");
    }
}
