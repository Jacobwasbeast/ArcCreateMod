using System.Collections.Generic;
using ConsolesForever.Core;
using ConsolesForever.Sounds;

namespace ArcCreate.Steam.Whistles;

public sealed class WhistleSize : IStringRepresentable
{
    private readonly string _name;

    private WhistleSize(string name, int index)
    {
        _name = name;
        Index = index;
    }

    internal static WhistleSize Small { get; } = new("small", 0);
    internal static WhistleSize Medium { get; } = new("medium", 1);
    internal static WhistleSize Large { get; } = new("large", 2);
    internal static IReadOnlyList<WhistleSize> All { get; } = new[] { Small, Medium, Large };

    internal int Index { get; }
    internal SoundEvent Sound { get; set; }
    internal WhistleSize Next => All[(Index + 1) % All.Count];

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
