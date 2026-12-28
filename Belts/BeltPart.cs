using ConsolesForever.Core;

namespace ArcCreate.Belts;

public sealed class BeltPart : IStringRepresentable
{
    private readonly string _name;

    private BeltPart(string name)
    {
        _name = name;
    }

    public static BeltPart Start { get; } = new("start");
    public static BeltPart Middle { get; } = new("middle");
    public static BeltPart End { get; } = new("end");
    public static BeltPart Pulley { get; } = new("pulley");

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
