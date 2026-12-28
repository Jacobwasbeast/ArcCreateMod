using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Util.Math;

namespace ArcCreate.ChainConveyors.Packages;

internal sealed class ChainBoxMotion
{
    private const double Reach = 1.5;
    private const double Fall = 0.25;
    private const double Keep = 0.75;
    private const double Pull = 0.25;
    private const double Hang = 9.0 / 16.0;
    private const float Turning = 0.25f;

    private Vector3d _place;
    private Vector3d _oldPlace;
    private Vector3d _target;
    private Vector3d _oldTarget;
    private Vector3d _speed;
    private float _yaw;
    private float _oldYaw;

    internal ChainBoxMotion(Vector3d point, float yaw)
    {
        _target = _oldTarget = _place = _oldPlace = GetHook(point);
        _yaw = _oldYaw = yaw;
    }

    internal int LastTick { get; set; }
    internal bool IsFlipped { get; set; }
    internal Vector3d Target => _target;

    internal Vector3d GetPlace(float partialTicks) => _oldPlace + (_place - _oldPlace) * partialTicks;

    internal Vector3d GetTarget(float partialTicks) => _oldTarget + (_target - _oldTarget) * partialTicks;

    internal float GetYaw(float partialTicks) => _oldYaw + Mth.WrapDegrees(_yaw - _oldYaw) * partialTicks;

    internal void Tick(Vector3d point, float yaw)
    {
        _oldTarget = _target;
        _oldPlace = _place;
        _oldYaw = _yaw;
        Vector3d behind = _place - point;
        if (behind.LengthSquared > Reach * Reach)
            _place = point + behind.Normalize() * Reach;
        _speed = (_speed - new Vector3d(0.0, Fall, 0.0)) * Keep + (point - _place) * Pull;
        _place += _speed;
        _target = GetHook(point);
        _yaw += Mth.WrapDegrees(yaw - _yaw) * Turning;
    }

    private static Vector3d GetHook(Vector3d point) => point - new Vector3d(0.0, Hang, 0.0);
}
