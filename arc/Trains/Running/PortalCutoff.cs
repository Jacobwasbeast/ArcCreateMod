using System;

namespace ArcCreate.Trains.Running;

internal readonly record struct PortalCutoff
{
    internal PortalCutoff(float share, int spacing)
    {
        int length = spacing + 2;
        First = share <= 0.0f ? int.MinValue :
            share >= 1.0f ? int.MaxValue : (int)Math.Floor(length * share) - spacing - 1;
        Last = share >= 0.0f ? int.MaxValue :
            share <= -1.0f ? int.MinValue : (int)Math.Ceiling(length * (share + 1.0f)) - spacing - 1;
    }

    internal static PortalCutoff None { get; } = new(0.0f, 0);

    internal int First { get; }
    internal int Last { get; }

    internal bool Shows(int depth) => depth > First && depth < Last;

    internal bool IsSeam(int depth) => depth == First || depth == Last;

    internal bool Contains(int depth) => depth >= First && depth <= Last;
}
