using ConsolesForever.Core;

namespace ArcCreate.Belts;

public sealed class BeltSlope : IStringRepresentable
{
    private readonly string _name;

    private BeltSlope(string name, int rise, bool carries)
    {
        _name = name;
        Rise = rise;
        Carries = carries;
    }

    public static BeltSlope Horizontal { get; } = new("horizontal", 0, true);
    public static BeltSlope Upward { get; } = new("upward", 1, true);
    public static BeltSlope Downward { get; } = new("downward", -1, true);
    public static BeltSlope Vertical { get; } = new("vertical", 0, false);
    public static BeltSlope Sideways { get; } = new("sideways", 0, false);

    public int Rise { get; }
    public bool Carries { get; }
    public bool IsDiagonal => Rise != 0;

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
