using ConsolesForever.Core;

namespace ArcCreate.Logistics.Chutes;

public sealed class ChuteShape : IStringRepresentable
{
    private readonly string _name;

    private ChuteShape(string name)
    {
        _name = name;
    }

    public static ChuteShape Normal { get; } = new("normal");
    public static ChuteShape Window { get; } = new("window");
    public static ChuteShape Intersection { get; } = new("intersection");
    public static ChuteShape Encased { get; } = new("encased");

    internal bool IsFull => this == Intersection || this == Encased;

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
