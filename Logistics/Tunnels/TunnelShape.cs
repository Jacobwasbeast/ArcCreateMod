using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Logistics.Tunnels;

public sealed class TunnelShape : IStringRepresentable
{
    private readonly string _name;

    private TunnelShape(string name, bool opensLeft = false, bool opensRight = false, bool isBetween = false)
    {
        _name = name;
        OpensLeft = opensLeft;
        OpensRight = opensRight;
        IsBetween = isBetween;
    }

    internal static TunnelShape Straight { get; } = new("straight");
    internal static TunnelShape Window { get; } = new("window", isBetween: true);
    internal static TunnelShape Closed { get; } = new("closed", isBetween: true);
    internal static TunnelShape Left { get; } = new("t_left", opensLeft: true);
    internal static TunnelShape Right { get; } = new("t_right", opensRight: true);
    internal static TunnelShape Cross { get; } = new("cross", opensLeft: true, opensRight: true);

    internal static HashSet<TunnelShape> All { get; } = new() { Straight, Window, Closed, Left, Right, Cross };

    internal bool OpensLeft { get; }
    internal bool OpensRight { get; }
    internal bool IsBetween { get; }
    internal bool IsJunction => OpensLeft || OpensRight;

    internal static TunnelShape Find(bool opensLeft, bool opensRight)
    {
        if (opensLeft)
            return opensRight ? Cross : Left;
        return opensRight ? Right : Straight;
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
