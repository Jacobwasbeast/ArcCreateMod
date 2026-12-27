using ConsolesForever.Core;

namespace ArcCreate.Trains.Curves;

internal sealed class Curve
{
    private CurveShape _shape;

    internal Curve(CurveEnd first, CurveEnd second, bool isPrimary, bool hasGirder)
    {
        First = first;
        Second = second;
        IsPrimary = isPrimary;
        HasGirder = hasGirder;
    }

    internal CurveEnd First { get; }
    internal CurveEnd Second { get; }
    internal bool IsPrimary { get; }
    internal bool HasGirder { get; }
    internal BlockPos Target => Second.Block;
    internal CurveShape Shape => _shape ??= new CurveShape(First, Second);
    internal bool IsSloped => First.Start.Y != Second.Start.Y;

    internal Curve Reverse() => new(Second, First, !IsPrimary, HasGirder);

    internal Curve WithFirst(CurveEnd first) => new(first, Second, IsPrimary, HasGirder);

    internal bool Matches(Curve other)
    {
        return HasGirder == other.HasGirder && (First.Matches(other.First) && Second.Matches(other.Second) ||
                                                First.Matches(other.Second) && Second.Matches(other.First));
    }
}
