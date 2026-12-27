using System.Numerics;
using ConsolesForever.Core;

namespace ArcCreate.Fluids.Pipes;

internal sealed class PressureNode
{
    private int _known;
    private int _pulled;
    private int _targets;
    private int _used;

    internal PressureNode(BlockPos pos, int distance)
    {
        Pos = pos;
        Distance = distance;
    }

    internal BlockPos Pos { get; }
    internal int Distance { get; }
    internal bool? LeadsSomewhere { get; set; }
    internal int UsedSides => BitOperations.PopCount((uint)_used);

    internal void Add(Direction side, bool pulls)
    {
        _known |= Bit(side);
        _pulled = pulls ? _pulled | Bit(side) : _pulled & ~Bit(side);
    }

    internal void AddTarget(Direction side, bool pulls)
    {
        Add(side, pulls);
        _targets |= Bit(side);
    }

    internal void Use(Direction side) => _used |= Bit(side);

    internal bool Uses(Direction side) => (_used & Bit(side)) != 0;

    internal bool Pulls(Direction side) => (_pulled & Bit(side)) != 0;

    internal bool IsTarget(Direction side) => (_targets & Bit(side)) != 0;

    internal bool Continues(Direction side, bool pulls) => (_known & Bit(side)) != 0 && Pulls(side) == pulls;

    private static int Bit(Direction side) => 1 << side.Data3D;
}
