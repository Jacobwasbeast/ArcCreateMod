using ConsolesForever.Core;

namespace ArcCreate.Decoration.Displays;

public sealed class TubeFace : IStringRepresentable
{
    private readonly string _name;

    private TubeFace(string name)
    {
        _name = name;
    }

    public static TubeFace Floor { get; } = new("floor");
    public static TubeFace Wall { get; } = new("wall");
    public static TubeFace WallReversed { get; } = new("wall_reversed");
    public static TubeFace Ceiling { get; } = new("ceiling");

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
