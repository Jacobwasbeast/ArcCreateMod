using System;
using ConsolesForever.Core;

namespace ArcCreate.Rendering.Schematics;

internal sealed class GhostMotion
{
    private const double Chase = 0.45;
    private const double Snap = 1.0 / 512.0;
    private const float HalfTurn = 180.0f;
    private const float FullTurn = 360.0f;

    private Vec3 _from;
    private Vec3 _at;
    private float _angleFrom;
    private float _angle;

    internal void Set(Vec3 centre, float angle)
    {
        _from = _at = centre;
        _angleFrom = _angle = angle;
    }

    internal void Tick(Vec3 centre, float angle)
    {
        _from = _at;
        _angleFrom = _angle;
        _at = new Vec3(Approach(_at.X, centre.X), Approach(_at.Y, centre.Y), Approach(_at.Z, centre.Z));
        float turn = (angle - _angle) % FullTurn;
        if (turn > HalfTurn)
            turn -= FullTurn;
        if (turn < -HalfTurn)
            turn += FullTurn;
        _angle = (float)Approach(_angle, _angle + turn);
    }

    internal Vec3 GetCentre(float partialTicks)
    {
        return new Vec3(_from.X + (_at.X - _from.X) * partialTicks, _from.Y + (_at.Y - _from.Y) * partialTicks,
            _from.Z + (_at.Z - _from.Z) * partialTicks);
    }

    internal float GetAngle(float partialTicks) => _angleFrom + (_angle - _angleFrom) * partialTicks;

    private static double Approach(double from, double to)
    {
        double left = to - from;
        return Math.Abs(left) < Snap ? to : from + left * Chase;
    }
}
