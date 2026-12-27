using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Trains.Curves;
using ArcCreate.Trains.Graph;
using ArcCreate.Trains.Travel;
using ConsolesForever.Core;
using ConsolesForever.Server;

namespace ArcCreate.Trains.Running;

internal static class TrainCollision
{
    private const double Farthest = 128.0;
    private const double TallestOverlap = 3.0;
    private const double Reach = 0.125;
    private const double SameDirection = 1.0 - 1.0E-5;
    private const double QuietSpeed = 0.2;
    private const double PowerPerSpeed = 3.0;
    private const double MostPower = 5.0;

    internal static void Check(Train train, Carriage carriage)
    {
        if (train.IsDerailed || FindSpan(carriage) is not { } span)
            return;
        if (train.Engine.Speed < 0.0)
            span = span.Reverse();
        foreach (Train other in train.Railway.Trains.All)
        {
            if (other == train || other.Graph != null && other.Graph != train.Graph ||
                FindHit(span, other) is not { } hit)
                continue;
            double speed = Math.Abs(train.Engine.Speed) + Math.Abs(other.Engine.Speed);
            if (speed > QuietSpeed)
                MinecraftServer.Instance.GetLevel(span.Dimension).Explode(null, hit.X, hit.Y, hit.Z,
                    (float)Math.Min(PowerPerSpeed * speed, MostPower), false, false, false, false,
                    false, -1.0f);
            train.Crash();
            other.Crash();
            return;
        }
    }

    internal static bool IsOccupied(Train train, TrackGraph graph, TrainSpan span)
    {
        foreach (Train other in train.Railway.Trains.All)
            if (other != train && (other.Graph == null || other.Graph == graph) && FindHit(span, other) != null)
                return true;
        return false;
    }

    private static TrainSpan? FindSpan(Carriage carriage)
    {
        TravellingPoint front = carriage.LeadingPoint;
        TravellingPoint back = carriage.TrailingPoint;
        if (front.Edge == null || back.Edge == null ||
            front.From.Location.Dimension != back.From.Location.Dimension)
            return null;
        return new TrainSpan(front.Place, back.Place, front.From.Location.Dimension);
    }

    private static Vector3d? FindHit(TrainSpan span, Train other)
    {
        Vector3d? last = null;
        foreach (Carriage carriage in other.Carriages)
        {
            if (FindSpan(carriage) is not { } next || next.Dimension != span.Dimension)
                continue;
            if (Math.Min((next.Start - span.Start).LengthSquared, (next.End - span.Start).LengthSquared) >
                Farthest * Farthest)
                return null;
            if (last is { } end && FindHit(span, new TrainSpan(end, next.Start, next.Dimension)) is { } between)
                return between;
            last = next.End;
            if (FindHit(span, next) is { } hit)
                return hit;
        }

        return null;
    }

    private static Vector3d? FindHit(TrainSpan span, TrainSpan other)
    {
        if (Math.Abs(span.End.Y - other.End.Y) > TallestOverlap &&
            Math.Abs(span.Start.Y - other.Start.Y) > TallestOverlap)
            return null;
        Vector3d along = span.End - span.Start;
        Vector3d otherAlong = other.End - other.Start;
        Vector3d direction = along.Normalize();
        Vector3d otherDirection = otherAlong.Normalize();
        (double First, double Second)? crossing = CurveMath.Intersect(span.Start, other.Start, direction,
            otherDirection, DirectionAxis.Y) ?? FindInLine(span.Start, other.Start, otherDirection);
        if (crossing is not { First: >= 0.0, Second: >= 0.0 } hit || hit.First > along.Length ||
            hit.Second > otherAlong.Length)
            return null;
        return span.Start + direction * hit.First;
    }

    private static (double First, double Second)? FindInLine(Vector3d start, Vector3d otherStart,
        Vector3d otherDirection)
    {
        Vector3d offset = start - otherStart;
        double position = offset.Dot(otherDirection);
        double beside = (offset - otherDirection * position).LengthSquared;
        if (beside > Reach * Reach)
            return null;
        Vector3d met = otherStart + otherDirection * (position + Math.Sqrt(Reach * Reach - beside));
        return (met - otherStart).Normalize().Dot(otherDirection) < SameDirection
            ? null
            : ((met - start).Length - Reach, (met - otherStart).Length - Reach);
    }
}
