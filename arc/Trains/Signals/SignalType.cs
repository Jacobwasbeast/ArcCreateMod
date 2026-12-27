using System.Collections.Generic;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Signals;

public sealed class SignalType : IStringRepresentable
{
    private readonly string _name;

    private SignalType(string name, SignalMode mode)
    {
        _name = name;
        Mode = mode;
    }

    internal static SignalType Entry { get; } = new("entry_signal", SignalMode.Entry);
    internal static SignalType Cross { get; } = new("cross_signal", SignalMode.Cross);
    internal static IReadOnlyList<SignalType> All { get; } = new[] { Entry, Cross };

    internal SignalMode Mode { get; }

    public string GetSerializedName() => _name;

    public override string ToString() => _name;
}
