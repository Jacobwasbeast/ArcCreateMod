using System;
using ArcCreate.Trains.Signals;

namespace ArcCreate.Trains.Graph;

internal sealed class EdgePointKind
{
    private static readonly EdgePointKind[] s_all = new EdgePointKind[1];

    private readonly Func<EdgePoint> _create;

    private EdgePointKind(int id, Func<EdgePoint> create)
    {
        Id = id;
        _create = create;
        s_all[id] = this;
    }

    internal static EdgePointKind Signal { get; } = new(0, () => new SignalBoundary());

    internal int Id { get; }

    internal static EdgePoint Create(int id) => id >= 0 && id < s_all.Length ? s_all[id].Create() : null;

    internal EdgePoint Create() => _create();
}
