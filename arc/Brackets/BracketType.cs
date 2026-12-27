using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Brackets;

public sealed class BracketType : IStringRepresentable
{
    private readonly string _name;

    private BracketType(string name)
    {
        _name = name;
    }

    internal static BracketType Pipe { get; } = new("pipe");
    internal static BracketType Cog { get; } = new("cog");
    internal static BracketType Shaft { get; } = new("shaft");
    internal static IReadOnlyList<BracketType> All { get; } = new[] { Pipe, Cog, Shaft };

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
