using System;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Tanks;

public sealed class TankShape : IStringRepresentable
{
    private readonly string _name;

    private TankShape(string name)
    {
        _name = name;
    }

    internal static TankShape Plain { get; } = new("plain");
    internal static TankShape Window { get; } = new("window");
    internal static TankShape WindowNorthWest { get; } = new("window_nw");
    internal static TankShape WindowSouthWest { get; } = new("window_sw");
    internal static TankShape WindowNorthEast { get; } = new("window_ne");
    internal static TankShape WindowSouthEast { get; } = new("window_se");

    internal static TankShape At(int width, int x, int z)
    {
        if (width == 1)
            return Window;
        if (width == 2)
            return x == 0 ? z == 0 ? WindowNorthWest : WindowSouthWest : z == 0 ? WindowNorthEast : WindowSouthEast;
        return Math.Abs(x - z) == 1 ? Window : Plain;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
