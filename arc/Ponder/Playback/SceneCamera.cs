using System;
using ArcCreate.Contraptions.Geometry;

namespace ArcCreate.Ponder.Playback;

internal sealed class SceneCamera
{
    internal const float Pitch = -35.0f;
    private const float FirstYaw = 145.0f;
    private const float BlockSize = 30.0f;
    private const float ChaseSpeed = 0.1f;
    private const float Close = 1.0f / 4096.0f;
    private const double DegreesToRadians = Math.PI / 180.0;

    private float _yaw = FirstYaw;
    private float _lastYaw = FirstYaw;
    private float _yawGoal = FirstYaw;

    internal float Scale { get; set; } = 1.0f;
    internal float Height { get; set; }
    internal int PlateX { get; set; }
    internal int PlateZ { get; set; }
    internal int PlateSize { get; set; }
    internal float BlockScale => BlockSize * Scale;

    internal Vector3d Shift => new((PlateSize + PlateX) / -2.0, -1.0 + Height, (PlateSize + PlateZ) / -2.0);

    internal void Turn(float degrees) => _yawGoal += degrees;

    internal float GetYaw(float partialTicks) => _lastYaw + (_yaw - _lastYaw) * partialTicks;

    internal void Tick()
    {
        _lastYaw = _yaw;
        float left = _yawGoal - _yaw;
        _yaw = Math.Abs(left) < Close ? _yawGoal : _yaw + left * ChaseSpeed;
    }

    internal (float X, float Y) Project(Vector3d point, float partialTicks)
    {
        Vector3d moved = point + Shift;
        double yaw = GetYaw(partialTicks) * DegreesToRadians;
        double x = moved.X * Math.Cos(yaw) + moved.Z * Math.Sin(yaw);
        double z = moved.Z * Math.Cos(yaw) - moved.X * Math.Sin(yaw);
        double y = -moved.Y * Math.Cos(Pitch * DegreesToRadians) - z * Math.Sin(Pitch * DegreesToRadians);
        return ((float)(x * BlockScale), (float)(y * BlockScale));
    }
}
