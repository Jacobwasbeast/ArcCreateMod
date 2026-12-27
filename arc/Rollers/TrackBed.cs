using System;
using System.Collections.Generic;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Carriages;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Running;
using ArcCreate.Trains.Travel;
using ConsolesForever.Core;
using ConsolesForever.Util.Math;

namespace ArcCreate.Rollers;

internal sealed class TrackBed
{
    private const double Reach = 2.0;
    private const double CurveDepth = 1.175;
    private const double HalfWidth = 0.575;
    private const double Half = 0.5;
    private const double SlabHeight = 0.5;
    private const double Rounding = 1.0E-3;
    private const double DiagonalLength = 1.125;

    private static readonly Vector3d s_up = new(0.0, 1.0, 0.0);

    private readonly Dictionary<(int X, int Z), double> _heights = new();
    private readonly double _side;

    private TrackBed(double side)
    {
        _side = side;
    }

    internal static List<RoadCell> Find(ActorContext context, BlockPos visited)
    {
        if (context.Contraption is not CarriageContraption contraption ||
            contraption.Entity is not CarriageEntity { Carriage: { LeadingBogey.IsOnTrack: true } carriage })
            return new List<RoadCell> { new(visited, false) };
        BlockPos local = context.Block.Pos;
        Vector3d forward = Vector3d.StepOf(contraption.Rear) * -1.0;
        var bed = new TrackBed(s_up.Cross(forward).Dot(Vector3d.CornerOf(local)));
        bool facesForward = AttachedActorBlock.FacingOf(context.State) == contraption.Rear.GetOpposite();
        bed.Follow(carriage.LeadingBogey.Trailing, contraption.GetDepth(local) + (facesForward ? 1.0 : 0.0),
            Railway.GetDimension(context.Level));
        return bed.GetCells(local.Y);
    }

    private void Follow(TravellingPoint wheel, double offset, int dimension)
    {
        var scout = new TravellingPoint(wheel.Edge, wheel.Position);
        scout.Travel(offset, new StraightAhead(null, dimension));
        scout.Travel(Reach, new StraightAhead(this, dimension));
    }

    private List<RoadCell> GetCells(int lift)
    {
        var cells = new List<RoadCell>(_heights.Count);
        foreach (((int x, int z), double height) in _heights)
        {
            int floor = Mth.Floor(height);
            cells.Add(new RoadCell(new BlockPos(x, floor + lift, z), height - floor >= SlabHeight));
        }

        return cells;
    }

    private void Lay(TrackEdge edge, double from, double to)
    {
        if (edge.Curve != null)
            LayCurve(edge.Curve.Shape, from / edge.Length, to / edge.Length);
        else
            LayStraight(edge, from, to);
    }

    private void LayStraight(TrackEdge edge, double from, double to)
    {
        Vector3d whole = edge.To.Position - edge.From.Position;
        var step = new Vector3d(Clamp(whole.X), Clamp(whole.Y), Clamp(whole.Z));
        double length = step.Length;
        bool isDiagonal = (step with { Y = 0.0 }).Length > DiagonalLength;
        int last = (int)Math.Ceiling(to / length - Rounding);
        for (int i = (int)Math.Floor(from / length + Rounding); i < last; i++)
        {
            Vector3d centre = edge.From.Position + step * (i + Half);
            double height = Math.Floor(centre.Y + Rounding) - 1.0;
            if (isDiagonal)
                LayDiagonal(centre, step with { Y = 0.0 }, height);
            else
                Put(centre + s_up.Cross(step) * _side, height);
        }
    }

    private void LayDiagonal(Vector3d centre, Vector3d step, double height)
    {
        Vector3d across = s_up.Cross(step) * Math.Sign(_side);
        double distance = Math.Abs(_side);
        double nextDistance = _side == 0.0 ? 0.0 : distance + 1.0;
        int halves = CountHalves(distance);
        int nextHalves = CountHalves(nextDistance);
        bool isBetween = halves % 2 == 1;
        if (isBetween || nextHalves % 2 == 0)
        {
            Vector3d row = centre + across * (halves / 2);
            Vector3d along = step.Normalize();
            Vector3d outward = across.Normalize();
            Put(row + (outward + along) * Half, height);
            Put(row + (outward - along) * Half, height);
        }

        if (!isBetween || nextHalves % 2 == 1)
            Put(centre + across * ((halves + 1) / 2), height);
    }

    private void LayCurve(CurveShape shape, double from, double to)
    {
        for (int segment = 0; segment < shape.Segments; segment++)
        {
            double start = shape.GetSegmentStart(segment);
            double end = shape.GetSegmentStart(segment + 1);
            if (end < from || start > to)
                continue;
            CurvePoint first = shape.GetPoint(start);
            CurvePoint second = shape.GetPoint(end);
            Vector3d firstBelow = GetBelow(first);
            Vector3d secondBelow = GetBelow(second);
            LayPiece(firstBelow + first.Across * (_side + HalfWidth), secondBelow + second.Across * (_side + HalfWidth),
                secondBelow + second.Across * (_side - HalfWidth), firstBelow + first.Across * (_side - HalfWidth),
                (firstBelow.Y + secondBelow.Y) * Half);
        }
    }

    private void LayPiece(Vector3d a, Vector3d b, Vector3d c, Vector3d d, double height)
    {
        int lastX = Mth.Floor(Math.Max(Math.Max(a.X, b.X), Math.Max(c.X, d.X)));
        int lastZ = Mth.Floor(Math.Max(Math.Max(a.Z, b.Z), Math.Max(c.Z, d.Z)));
        int firstZ = Mth.Floor(Math.Min(Math.Min(a.Z, b.Z), Math.Min(c.Z, d.Z)));
        for (int x = Mth.Floor(Math.Min(Math.Min(a.X, b.X), Math.Min(c.X, d.X))); x <= lastX; x++)
            for (int z = firstZ; z <= lastZ; z++)
            {
                var centre = new Vector3d(x + Half, 0.0, z + Half);
                if (IsWithin(a, b, c, centre) || IsWithin(a, c, d, centre))
                    Put(centre, height);
            }
    }

    private void Put(Vector3d at, double height)
    {
        (int, int) cell = (Mth.Floor(at.X), Mth.Floor(at.Z));
        if (!_heights.TryGetValue(cell, out double known) || known > height)
            _heights[cell] = height;
    }

    private static Vector3d GetBelow(CurvePoint point)
    {
        return point.Position + new Vector3d(0.0, CurveShape.RailLift, 0.0) - point.Up * CurveDepth;
    }

    private static int CountHalves(double distance) => (int)(distance * Math.Sqrt(2.0) + Half);

    private static double Clamp(double value) => Math.Clamp(value, -1.0, 1.0);

    private static bool IsWithin(Vector3d a, Vector3d b, Vector3d c, Vector3d point)
    {
        double first = GetSide(a, b, point);
        double second = GetSide(b, c, point);
        double third = GetSide(c, a, point);
        return first >= 0.0 && second >= 0.0 && third >= 0.0 || first <= 0.0 && second <= 0.0 && third <= 0.0;
    }

    private static double GetSide(Vector3d from, Vector3d to, Vector3d point)
    {
        return (to.X - from.X) * (point.Z - from.Z) - (to.Z - from.Z) * (point.X - from.X);
    }

    private sealed class StraightAhead : TravelGuide
    {
        private readonly TrackBed _bed;
        private readonly int _dimension;

        internal StraightAhead(TrackBed bed, int dimension)
        {
            _bed = bed;
            _dimension = dimension;
        }

        internal override TrackEdge Choose(TravellingPoint point, List<TrackEdge> choices, bool isForward)
        {
            return Steering.Choose(point, choices, SteerDirection.None);
        }

        internal override void Cover(TrackEdge edge, double from, double to)
        {
            if (_bed != null && !edge.IsBetweenDimensions && edge.From.Location.Dimension == _dimension)
                _bed.Lay(edge, from, Math.Min(to, edge.Length));
        }
    }
}
