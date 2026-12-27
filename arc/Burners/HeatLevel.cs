using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Burners;

public sealed class HeatLevel : IStringRepresentable
{
    private readonly string _name;

    private HeatLevel(string name, int index)
    {
        _name = name;
        Index = index;
    }

    public static HeatLevel None { get; } = new("none", 0);
    public static HeatLevel Smouldering { get; } = new("smouldering", 1);
    public static HeatLevel Fading { get; } = new("fading", 2);
    public static HeatLevel Kindled { get; } = new("kindled", 3);
    public static HeatLevel Seething { get; } = new("seething", 4);

    internal static IReadOnlyList<HeatLevel> All { get; } = new[] { None, Smouldering, Fading, Kindled, Seething };

    internal int Index { get; }

    internal bool IsAtLeast(HeatLevel other) => Index >= other.Index;

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
