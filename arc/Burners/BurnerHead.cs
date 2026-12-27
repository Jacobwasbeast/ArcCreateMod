using System;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Burners;

internal sealed class BurnerHead
{
    private const float HalfTurn = 180.0f;
    private const float QuarterTurn = 90.0f;
    private const float LiftEase = 0.25f;
    private const float LookEase = 0.25f;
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
            _angle += Mth.Clamp(Mth.WrapDegrees(AngleTo(pos, player) - _angle) * LookEase, -LookLimit, LookLimit);
    }

    private static float AngleTo(BlockPos pos, Player player)
    {
        double x = player.X - (pos.X + 0.5);
        double z = player.Z - (pos.Z + 0.5);
        return (float)(-Math.Atan2(z, x) * HalfTurn / Math.PI) - QuarterTurn;
    }
}
