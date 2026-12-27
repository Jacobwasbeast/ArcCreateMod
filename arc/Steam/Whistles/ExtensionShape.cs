using ConsolesForever.Core;

namespace ArcCreate.Steam.Whistles;

public sealed class ExtensionShape : IStringRepresentable
{
    private readonly string _name;

    private ExtensionShape(string name, int index, double height)
    {
        _name = name;
        Index = index;
        Height = height;
    }

    internal static ExtensionShape Single { get; } = new("single", 0, 10.0);
    internal static ExtensionShape Double { get; } = new("double", 1, 18.0);
    internal static ExtensionShape Connected { get; } = new("double_connected", 2, 16.0);

    internal int Index { get; }
    internal double Height { get; }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
