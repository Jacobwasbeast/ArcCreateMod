using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Gantries;

public sealed class GantryPart : IStringRepresentable
{
    private readonly string _name;

    private GantryPart(string name)
    {
        _name = name;
    }

    public static GantryPart Start { get; } = new("start");
    public static GantryPart Middle { get; } = new("middle");
    public static GantryPart End { get; } = new("end");
    public static GantryPart Single { get; } = new("single");

    internal static HashSet<GantryPart> All { get; } = new() { Start, Middle, End, Single };

    internal static GantryPart Of(bool hasNext, bool hasPrevious)
    {
        if (hasNext)
            return hasPrevious ? Middle : Start;
        return hasPrevious ? End : Single;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
