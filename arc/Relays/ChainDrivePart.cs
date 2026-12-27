using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Relays;

public sealed class ChainDrivePart : IStringRepresentable
{
    private readonly string _name;
    private readonly bool _goesForward;
    private readonly bool _goesBack;

    private ChainDrivePart(string name, bool goesForward, bool goesBack)
    {
        _name = name;
        _goesForward = goesForward;
        _goesBack = goesBack;
    }

    internal static ChainDrivePart Start { get; } = new("start", true, false);
    internal static ChainDrivePart Middle { get; } = new("middle", true, true);
    internal static ChainDrivePart End { get; } = new("end", false, true);
    internal static ChainDrivePart None { get; } = new("none", false, false);

    internal static HashSet<ChainDrivePart> All { get; } = new() { Start, Middle, End, None };

    internal ChainDrivePart Reversed => Find(_goesBack, _goesForward);

    internal bool Goes(bool forward) => forward ? _goesForward : _goesBack;

    internal ChainDrivePart With(bool forward, bool isJoined)
    {
        return forward ? Find(isJoined, _goesBack) : Find(_goesForward, isJoined);
    }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;

    private static ChainDrivePart Find(bool goesForward, bool goesBack)
    {
        if (goesForward)
            return goesBack ? Middle : Start;
        return goesBack ? End : None;
    }
}
