using System;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;

namespace ArcCreate.Schematics.Cannon;

internal sealed class CannonAim
{
    private const float Ease = 0.5f;
    private const float RestingPitch = 40.0f;
    private const float PitchOffset = 10.0f;
    private const double DegreesPerRadian = 180.0 / Math.PI;

    private float _lastYaw;
    private float _yaw;
    private float _lastPitch = RestingPitch;
    private float _pitch = RestingPitch;
    private bool _isSet;

    internal float GetYaw(float partialTicks) => Angles.Between(_lastYaw, _yaw, partialTicks);

    internal float GetPitch(float partialTicks) => _lastPitch + (_pitch - _lastPitch) * partialTicks;

    internal void Tick(BlockPos cannon, BlockPos? target, float restingYaw)
    {
        float yaw = restingYaw;
        float pitch = RestingPitch;
        if (target is { } aimed)
        {
            double x = aimed.X - cannon.X;
            double z = aimed.Z - cannon.Z;
            double distance = Math.Sqrt(x * x + z * z);
            yaw = (float)(Math.Atan2(x, z) * DegreesPerRadian);
            pitch = (float)(Math.Atan2(distance, (aimed.Y - cannon.Y) * 3.0 + distance * 2.0) * DegreesPerRadian) +
                    PitchOffset;
        }

        _lastYaw = _yaw;
        _lastPitch = _pitch;
        float share = _isSet ? Ease : 1.0f;
        _yaw = Angles.Between(_yaw, yaw, share);
        _pitch += (pitch - _pitch) * share;
        _isSet = true;
    }
}
