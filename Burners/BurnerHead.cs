using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Burners;

internal sealed class BurnerHead
{
    private const float HalfTurn = 180.0f;
    private const float QuarterTurn = 90.0f;
    private const float LiftEase = 0.25f;
    private const float LookEase = 0.25f;
    private const float WatchEase = 0.5f;
    private const float LookLimit = 5.0f;
    private const float WorkEase = 0.125f;
    private const double WatchRange = 64.0;

    private float _angle;
    private float _lastAngle;
    private float _lift;
    private float _lastLift;
    private bool _started;

    internal float GetAngle(float partialTicks) => _lastAngle + (_angle - _lastAngle) * partialTicks;

    internal float GetLift(float partialTicks) => _lastLift + (_lift - _lastLift) * partialTicks;

    internal void Tick(Level level, BlockPos pos, Direction facing, bool isHeating)
    {
        float forward = (facing.Axis == DirectionAxis.X ? -facing.ToYRot() : facing.ToYRot()) + HalfTurn;
        if (!_started)
        {
            _started = true;
            _angle = forward;
        }

        _lastAngle = _angle;
        _lastLift = _lift;
        _lift += Mth.Clamp(((isHeating ? 1.0f : 0.0f) - _lift) * LiftEase, -LiftEase, LiftEase);
        if (isHeating)
            _angle += Mth.WrapDegrees(forward - _angle) * WorkEase;
        else if (level.GetNearestPlayer(pos.X + 0.5, pos.Y + 0.5, pos.Z + 0.5, WatchRange, false,
                     WatchRange) is { } player)
            _angle += Mth.Clamp(
                Mth.WrapDegrees(AngleTo(player.X - pos.X - 0.5, player.Z - pos.Z - 0.5) - _angle) * LookEase,
                -LookLimit, LookLimit);
    }

    internal void Watch(Vector3d towards) => Watch(towards, LookLimit);

    internal void LookAhead(Vector3d motion) => Watch(motion, HalfTurn);

    private void Watch(Vector3d towards, float limit)
    {
        float angle = AngleTo(towards.X, towards.Z);
        if (!_started)
        {
            _started = true;
            _angle = angle;
        }

        _lastAngle = _angle;
        _angle += Mth.Clamp(Mth.WrapDegrees(angle - _angle) * WatchEase, -limit, limit);
    }

    private static float AngleTo(double x, double z)
    {
        return (float)(-Math.Atan2(z, x) * HalfTurn / Math.PI) - QuarterTurn;
    }
}
