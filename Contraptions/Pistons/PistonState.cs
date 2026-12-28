using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Pistons;

public sealed class PistonState : IStringRepresentable
{
    private readonly string _name;

    private PistonState(string name)
    {
        _name = name;
    }

    public static PistonState Retracted { get; } = new("retracted");
    public static PistonState Moving { get; } = new("moving");
    public static PistonState Extended { get; } = new("extended");

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
