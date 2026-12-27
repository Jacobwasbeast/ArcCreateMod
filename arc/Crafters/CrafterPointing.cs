using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Crafters;

public sealed class CrafterPointing : IStringRepresentable
{
    private readonly string _name;

    private CrafterPointing(string name, int id, int offsetX, int offsetY, int layer, float degrees)
    {
        _name = name;
        Id = id;
        OffsetX = offsetX;
        OffsetY = offsetY;
        Layer = layer;
        Degrees = degrees;
    }

    internal static CrafterPointing Up { get; } = new("up", 0, 0, -1, -1, 0.0f);
    internal static CrafterPointing Left { get; } = new("left", 1, 1, 0, 2, 270.0f);
    internal static CrafterPointing Down { get; } = new("down", 2, 0, 1, 1, 180.0f);
    internal static CrafterPointing Right { get; } = new("right", 3, -1, 0, -2, 90.0f);

    internal static CrafterPointing[] InOrder { get; } = { Up, Left, Down, Right };
    internal static HashSet<CrafterPointing> All { get; } = new(InOrder);

    internal int Id { get; }
    internal int OffsetX { get; }
    internal int OffsetY { get; }
    internal int Layer { get; }
    internal float Degrees { get; }
    internal CrafterPointing Next => InOrder[(Id + 1) % InOrder.Length];

    internal static CrafterPointing Against(Direction clicked, Direction facing)
    {
        if (clicked.Axis == facing.Axis)
            return clicked == facing == (facing.Axis == DirectionAxis.Z) ? Right : Left;
        foreach (CrafterPointing pointing in InOrder)
            if (pointing.GetTarget(facing) == clicked.GetOpposite())
                return pointing;
        return Up;
    }

    internal Direction GetTarget(Direction facing)
    {
        if (this == Up)
            return Direction.UP;
        if (this == Down)
            return Direction.Down;
        return this == Left ? facing.GetClockWise() : facing.GetCounterClockWise();
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
