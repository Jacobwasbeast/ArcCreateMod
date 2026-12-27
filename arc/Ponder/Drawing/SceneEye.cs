using System;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Client.Players;
using ConsolesForever.Entities;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Ponder.Drawing;

internal sealed class SceneEye
{
    private const float HalfTurn = 180.0f;
    private const float DegreesToRadians = MathF.PI / 180.0f;

    private (float X, float Y, float Z, float Y2, float X2) _before;

    internal SceneEye(Level level)
    {
        Entity = new ItemEntity(level, 0.0, 0.0, 0.0, ItemInstance.Empty);
    }

    internal Entity Entity { get; }

    internal void Begin(float yaw)
    {
        _before = (Camera.CameraXOff, Camera.CameraYOff, Camera.CameraZOff, Camera.CameraYOff2, Camera.CameraXOff2);
        float turn = yaw + HalfTurn;
        Entity.YRot = Entity.YRotO = turn;
        Entity.XRot = Entity.XRotO = -SceneCamera.Pitch;
        (float sinYaw, float cosYaw) = MathF.SinCos(turn * DegreesToRadians);
        (float sinPitch, float cosPitch) = MathF.SinCos(-SceneCamera.Pitch * DegreesToRadians);
        Camera.CameraXOff = cosYaw;
        Camera.CameraZOff = sinYaw;
        Camera.CameraYOff2 = -sinYaw * sinPitch;
        Camera.CameraXOff2 = cosYaw * sinPitch;
        Camera.CameraYOff = cosPitch;
    }

    internal void End()
    {
        (Camera.CameraXOff, Camera.CameraYOff, Camera.CameraZOff, Camera.CameraYOff2, Camera.CameraXOff2) = _before;
    }
}
