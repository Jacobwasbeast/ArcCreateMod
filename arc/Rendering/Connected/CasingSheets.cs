namespace ArcCreate.Rendering.Connected;

internal static class CasingSheets
{
    internal static JoinedSheet Andesite { get; } = new(TileLayout.Full, "andesite_casing");
    internal static JoinedSheet Brass { get; } = new(TileLayout.Full, "brass_casing");
    internal static JoinedSheet Copper { get; } = new(TileLayout.Full, "copper_casing");
    internal static JoinedSheet Shadow { get; } = new(TileLayout.Full, "shadow_steel_casing");
    internal static JoinedSheet Radiant { get; } = new(TileLayout.Full, "refined_radiance_casing");
    internal static JoinedSheet Railway { get; } = new(TileLayout.Full, "railway_casing");
    internal static JoinedSheet RailwaySide { get; } = new(TileLayout.Full, "railway_casing_side");
}
