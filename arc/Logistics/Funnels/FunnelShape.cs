using ConsolesForever.Core;

namespace ArcCreate.Logistics.Funnels;

public sealed class FunnelShape : IStringRepresentable
{
    private readonly string _name;

    private FunnelShape(string name)
    {
        _name = name;
    }

    internal static FunnelShape Retracted { get; } = new("retracted");
    internal static FunnelShape Extended { get; } = new("extended");
    internal static FunnelShape Pushing { get; } = new("pushing");
    internal static FunnelShape Pulling { get; } = new("pulling");

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
