using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Tracks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Trains.Placement;

internal sealed class TrackRun
{
    internal TrackRun(TrackStart start, BlockState state)
    {
        Pos = start.Pos;
        Normal = start.Normal;
        Axis = start.Axis;
        End = start.End;
        Shape = TrackBlock.Is(state) ? TrackBlock.ShapeOf(state).WithoutPortal() : null;
    }

    internal BlockPos Pos { get; }
    internal TrackShape Shape { get; }
    internal Vector3d Normal { get; }
    internal Vector3d Axis { get; private set; }
    internal Vector3d End { get; private set; }
    internal int Extent { get; set; }
    internal Vector3d Along => Axis.Normalize();
    internal BlockPos Last => GetPos(Extent);

    internal BlockPos GetPos(int step) => Pos + (Axis * step).ToBlockPos();

    internal void Reverse()
    {
        Axis *= -1.0;
        End = TrackStart.GetEnd(Pos, Axis);
    }

    internal CurveEnd GetCurveEnd() => new(Last, End + Axis * Extent, Along, Normal);
}
