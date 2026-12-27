using ConsolesForever.Core;

namespace ArcCreate.Burners;

public sealed class FlameType : IStringRepresentable
{
    private readonly string _name;

    private FlameType(string name)
    {
        _name = name;
    }

    public static FlameType Regular { get; } = new("regular");
    public static FlameType Soul { get; } = new("soul");

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
