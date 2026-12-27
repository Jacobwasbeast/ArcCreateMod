using ConsolesForever.Core;

namespace ArcCreate.Decoration.Metalwork;

public sealed class BracketKind : IStringRepresentable
{
    private readonly string _name;

    private BracketKind(string name)
    {
        _name = name;
    }

    public static BracketKind Pipe { get; } = new("pipe");
    public static BracketKind Cog { get; } = new("cog");
    public static BracketKind Shaft { get; } = new("shaft");

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
