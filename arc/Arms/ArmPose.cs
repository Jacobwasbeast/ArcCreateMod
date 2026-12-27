using System;
using ConsolesForever.Core;

namespace ArcCreate.Arms;

internal readonly struct ArmPose
{
    private const double ShoulderHeight = 6.0 / 16.0;
    private const double LowerLength = 14.0 / 16.0;
    private const double UpperLength = 15.0 / 16.0;
    private const double ShortestReach = 1.0 / 8.0;
    private const double Approach = 0.5;
    private const float HeadAngle = 135.0f;
    private const float HalfTurn = 180.0f;
    private const float FullTurn = 360.0f;
    private const double DegreesPerRadian = 180.0 / Math.PI;

    private ArmPose(float baseAngle, float lower, float upper, float head)
    {
        Base = baseAngle;
        Lower = lower;
        Upper = upper;
        Head = head;
    }

    internal static ArmPose Resting { get; } = new(0.0f, 135.0f, 45.0f, 0.0f);

    internal float Base { get; }
    internal float Lower { get; }
    internal float Upper { get; }
    internal float Head { get; }

    internal static ArmPose Reach(BlockPos arm, Vec3 target, Direction claw, bool isOnCeiling)
    {
        double up = isOnCeiling ? -1.0 : 1.0;
        double originX = arm.X + 0.5;
        double originY = arm.Y + 0.5 + ShoulderHeight * up;
        double originZ = arm.Z + 0.5;
        double x = target.X - claw.StepX * Approach - originX;
        double y = (target.Y - claw.StepY * Approach - originY) * up;
        double z = target.Z - claw.StepZ * Approach - originZ;
        double across = Math.Sqrt(x * x + z * z);
        float baseAngle = Degrees(Math.Atan2(x, z)) + HalfTurn;
        if (isOnCeiling)
            baseAngle = HalfTurn - baseAngle;
        double reach = Math.Clamp(Math.Sqrt(y * y + across * across), ShortestReach, LowerLength + UpperLength);
        double lower = Bend(LowerLength, reach, UpperLength) + Math.Atan2(y, across);
        double upper = Bend(LowerLength, UpperLength, reach);

        double height = LowerLength - UpperLength * Math.Cos(upper);
        double depth = -UpperLength * Math.Sin(upper);
        double headHeight = height * Math.Sin(lower) + depth * Math.Cos(lower);
        double headDepth = depth * Math.Sin(lower) - height * Math.Cos(lower);
        double turn = baseAngle / DegreesPerRadian;
        double headX = target.X - originX - headDepth * Math.Sin(turn);
        double headY = (target.Y - originY) * up - headHeight;
        double headZ = target.Z - originZ - headDepth * Math.Cos(turn) * up;
        double headAcross = Math.Sqrt(headX * headX + headZ * headZ);
        float head = Degrees(lower + upper) + HeadAngle - Degrees(Math.Atan2(headY, headAcross));
        return new ArmPose(baseAngle, Degrees(lower), Degrees(upper), -head);
    }

    internal static ArmPose Move(ArmPose from, ArmPose to, float baseAngle, float progress)
    {
        return new ArmPose(baseAngle, from.Lower + (to.Lower - from.Lower) * progress,
            from.Upper + (to.Upper - from.Upper) * progress,
            Turn(from.Head % FullTurn, to.Head % FullTurn, progress));
    }

    internal static float Turn(float from, float to, float progress)
    {
        float difference = ((to - from) % FullTurn + FullTurn + HalfTurn) % FullTurn - HalfTurn;
        return from + difference * progress;
    }

    private static double Bend(double first, double second, double opposite)
    {
        double angle = Math.Acos((first * first + second * second - opposite * opposite) / (2.0 * first * second));
        return double.IsNaN(angle) ? 0.0 : angle;
    }

    private static float Degrees(double radians) => (float)(radians * DegreesPerRadian);
}
