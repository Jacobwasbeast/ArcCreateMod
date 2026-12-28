using System;
using ConsolesForever.Core;

namespace ArcCreate.ChainConveyors;

internal sealed class ChainLink
{
    private const float Spread = 35.0f;
    private const float HalfTurn = 180.0f;
    private const double Radius = 1.25;
    private const double Height = 6.0 / 16.0;
    internal const double Thickness = 0.175;
    private const double BlocksPerChain = 2.5;
    private const double BlocksWithoutStops = 3.0;
    private const float StopOffset = 0.025f;

    private readonly double _forwardX;
    private readonly double _forwardY;
    private readonly double _forwardZ;
    private readonly double _level;

    internal ChainLink(BlockPos conveyor, BlockPos offset, bool reversed)
    {
        float spread = reversed ? -Spread : Spread;
        Offset = offset;
        Angle = LoopAngle.Wrap(LoopAngle.Of(offset.X, offset.Z) - spread);
        ArrivalAngle = LoopAngle.Wrap(Angle + HalfTurn + 2.0f * spread);
        Start = LoopAngle.GetPoint(conveyor, Angle, Radius, Height);
        End = LoopAngle.GetPoint(conveyor + offset, ArrivalAngle, Radius, Height);
        Length = (float)Start.DistanceTo(End);
        _forwardX = (End.X - Start.X) / Length;
        _forwardY = (End.Y - Start.Y) / Length;
        _forwardZ = (End.Z - Start.Z) / Length;
        _level = Math.Sqrt(_forwardX * _forwardX + _forwardZ * _forwardZ);
        Yaw = LoopAngle.Of(_forwardX, _forwardZ);
        Pitch = LoopAngle.Of(_forwardY, _level);
    }

    internal BlockPos Offset { get; }
    internal float Angle { get; }
    internal float ArrivalAngle { get; }
    internal Vec3 Start { get; }
    internal Vec3 End { get; }
    internal float Length { get; }
    internal float Yaw { get; }
    internal float Pitch { get; }

    internal static double GetSpan(BlockPos offset) => Math.Sqrt(offset.DistSqr(BlockPos.Zero));

    internal static int GetCost(BlockPos offset)
    {
        return Math.Max((int)Math.Floor(GetSpan(offset) / BlocksPerChain + 0.5), 1);
    }

    internal Vec3 GetPoint(double position)
    {
        position = Math.Min(Length, position);
        return Vec3.NewTemp(Start.X + _forwardX * position, Start.Y + _forwardY * position,
            Start.Z + _forwardZ * position);
    }

    internal Vec3 GetCorner(double position, double side, double up)
    {
        Vec3 point = GetPoint(position);
        double sideX = _forwardZ / _level;
        double sideZ = -_forwardX / _level;
        return Vec3.NewTemp(point.X + sideX * side + _forwardY * sideZ * up, point.Y + _level * up,
            point.Z + sideZ * side - _forwardY * sideX * up);
    }

    internal double? FindHit(Vec3 eye, Vec3 view, double reach)
    {
        double x = eye.X - Start.X;
        double y = eye.Y - Start.Y;
        double z = eye.Z - Start.Z;
        double sideX = _forwardZ / _level;
        double sideZ = -_forwardX / _level;
        double upX = _forwardY * sideZ;
        double upZ = -_forwardY * sideX;
        double nearest = 0.0;
        double farthest = reach;
        bool isHit = Cut(x * _forwardX + y * _forwardY + z * _forwardZ,
                         view.X * _forwardX + view.Y * _forwardY + view.Z * _forwardZ, 0.0, Length, ref nearest,
                         ref farthest) &&
                     Cut(x * sideX + z * sideZ, view.X * sideX + view.Z * sideZ, -Thickness, Thickness, ref nearest,
                         ref farthest) &&
                     Cut(x * upX + y * _level + z * upZ, view.X * upX + view.Y * _level + view.Z * upZ, -Thickness,
                         Thickness, ref nearest, ref farthest);
        return isHit ? nearest : null;
    }

    internal float GetStop(Vec3 hit)
    {
        float margin = Length - (float)Math.Floor(GetSpan(Offset) - BlocksWithoutStops + 0.5);
        double along = Math.Min(Length, hit.DistanceTo(Start)) - margin;
        along = Math.Max(Math.Min(along, Length - 2.0 * margin), 0.0);
        return (float)Math.Floor(along + 0.5) + margin + StopOffset;
    }

    internal Vec3[] GetPointsAlongBoth(BlockPos conveyor, int count)
    {
        double sideX = -_forwardZ / _level;
        double sideZ = _forwardX / _level;
        double across = 2.0 * ((Start.X - conveyor.X - 0.5) * sideX + (Start.Z - conveyor.Z - 0.5) * sideZ);
        var points = new Vec3[count];
        int first = count - count / 2;
        for (int i = 0; i < count; i++)
        {
            bool isFirst = i < first;
            double along = isFirst ? (i + 0.5) / first : (i - first + 0.5) / (count - first);
            Vec3 point = GetPoint(along * Length);
            points[i] = isFirst
                ? new Vec3(point.X, point.Y, point.Z)
                : new Vec3(point.X - sideX * across, point.Y, point.Z - sideZ * across);
        }

        return points;
    }

    private static bool Cut(double from, double speed, double low, double high, ref double nearest,
        ref double farthest)
    {
        if (speed == 0.0)
            return from >= low && from <= high;
        double enter = (low - from) / speed;
        double leave = (high - from) / speed;
        nearest = Math.Max(nearest, Math.Min(enter, leave));
        farthest = Math.Min(farthest, Math.Max(enter, leave));
        return nearest <= farthest;
    }
}
