using System;
using ArcCreate.Settings.Server;
using ConsolesForever.Core;
using ConsolesForever.Entities;

namespace ArcCreate.Logistics.Ejectors;

internal sealed class LaunchArc
{
    private const double AcrossDrag = 0.91;
    private const double UprightDrag = 0.98;
    private const double FallPerTick = 0.0784;
    private const double AcrossReach = 10.6033;
    private const double UprightReach = 49.4983;
    private const double FallReach = 194.033;
    private const double FallSpeed = 3.92;
    private const double PeakTurn = 98.0;
    private const double PeakGain = 25.0;
    private const double LowPeak = 1.0;
    private const double HighPeak = 4.0;

    private static readonly double s_peakDecay = 2.0 * Math.Log(7.0) - 2.0 * Math.Log(5.0) - Math.Log(2.0);

    private readonly double _across;
    private readonly double _upright;

    internal LaunchArc(int distance, int rise)
    {
        Distance = distance;
        Rise = rise;
        double target = distance + 0.5;
        double error = -0.0007 * target * target + 0.484 - Math.Min(5, rise) / 5.0 *
            Math.Min(1.0, 0.076 * distance - 0.0014 * distance * distance);
        double peak = Math.Max(0.0, rise + target / 8.0) + (distance <= 1 ? LowPeak : HighPeak);
        _upright = Math.Sqrt(2.0 * peak / 13.0) + 0.015 * peak;
        double ticksToPeak = Math.Log(PeakTurn / (PeakGain * _upright + PeakTurn)) / s_peakDecay;
        double drop = peak - _upright;
        Ticks = Math.Sqrt(drop) * 4.87 + 0.115 * drop + ticksToPeak;
        _across = (target - error) / (AcrossReach * (1.0 - Math.Pow(AcrossDrag, Ticks)));
    }

    internal int Distance { get; }
    internal int Rise { get; }
    internal double Ticks { get; }

    internal static LaunchArc Limited(int distance, int rise)
    {
        int farthest = KineticSettings.FarthestLaunch.Value;
        return new LaunchArc(Math.Clamp(distance, 1, Math.Max(farthest, 1)), Math.Clamp(rise, -farthest, farthest));
    }

    internal void Launch(Entity entity, Direction facing)
    {
        entity.Xd = facing.StepX * _across * AcrossDrag;
        entity.Yd = _upright * UprightDrag;
        entity.Zd = facing.StepZ * _across * AcrossDrag;
    }

    internal (double X, double Y, double Z) GetPoint(double time, Direction facing)
    {
        double across = _across * AcrossReach * (1.0 - Math.Pow(AcrossDrag, time));
        double drag = Math.Pow(UprightDrag, time);
        double up = _upright * UprightReach * (1.0 - drag) + FallReach * (1.0 - drag) - FallSpeed * time;
        double progress = Math.Clamp(time / Ticks, 0.0, 1.0);
        double correction = progress * progress * progress;
        up += (Rise - up) * correction * 0.5;
        across += (Distance - across) * correction;
        return (0.5 + facing.StepX * across, 0.5 + up, 0.5 + facing.StepZ * across);
    }

    internal (double X, double Y, double Z) GetMotion(double time, Direction facing)
    {
        double across = _across * Math.Pow(AcrossDrag, time);
        double drag = Math.Pow(UprightDrag, time);
        double up = _upright * drag - (1.0 - drag) / (1.0 - UprightDrag) * FallPerTick;
        return (facing.StepX * across, up, facing.StepZ * across);
    }
}
