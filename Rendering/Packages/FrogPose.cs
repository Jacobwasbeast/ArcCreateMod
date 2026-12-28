using System;
using ArcCreate.Contraptions.Geometry;
using ArcCreate.Packages.Ports;

namespace ArcCreate.Rendering.Packages;

internal readonly struct FrogPose
{
    private const float RadiansToDegrees = 180.0f / MathF.PI;
    private const float Hang = 0.75f;
    private const float MouthDepth = 3.0f / 16.0f;
    private const float RestingPitch = 80.0f;
    private const float LowestPitch = 60.0f;
    private const float HighestPitch = 100.0f;
    private const float OpenPitch = 60.0f;
    private const float OpenTongue = 0.25f;

    internal FrogPose(FrogportBlockEntity port, float partialTicks)
    {
        FrogTongue tongue = port.Tongue;
        bool isMoving = tongue.IsMoving;
        bool isSending = isMoving && tongue.IsSending;
        float reach = 0.0f;
        float pitch = RestingPitch;
        Vector3d way = Vector3d.Zero;
        TonguePitch = 0.0f;
        if (port.Target?.FindPoint(port) is { } point)
        {
            way = point - Vector3d.CentreOf(port.Pos) - new Vector3d(0.0, isSending ? 0.0 : Hang, 0.0);
            float level = (float)Math.Sqrt(way.X * way.X + way.Z * way.Z);
            TonguePitch = MathF.Atan2((float)way.Y, level + MouthDepth) * RadiansToDegrees;
            reach = Math.Max((float)way.Length, 1.0f);
            pitch = Math.Clamp(TonguePitch * 2.0f, LowestPitch, HighestPitch);
        }

        float length = 0.0f;
        float distance = 0.0f;
        BoxScale = 0.0f;
        if (isMoving)
        {
            float progress = tongue.GetProgress(partialTicks);
            if (isSending)
            {
                distance = Math.Max(reach * Math.Min(1.0f, (progress - 0.25f) * 3.0f),
                    reach * GetBump((progress - 0.25f) * 4.0f));
                length = reach * GetBump((progress * 1.25f - 0.25f) * 4.0f);
                pitch *= GetBump(progress * 1.25f * 2.0f);
                BoxScale = 0.25f + progress * 0.75f;
            }
            else
            {
                length = reach * MathF.Pow(Math.Max(0.0f, 1.0f - progress * 1.25f), 5.0f);
                distance = length;
                pitch *= 1.0f - Math.Clamp((MathF.Pow(progress * 1.5f, 2.0f) - 0.5f) * 2.0f, 0.0f, 1.0f);
                BoxScale = Math.Max(0.5f, 1.0f - progress * 1.25f);
            }
        }
        else
        {
            float expecting = port.GetExpecting(partialTicks);
            pitch *= expecting > 0.0f ? GetBump(expecting * 1.25f * 2.0f) : 0.0f;
        }

        float opening = port.GetOpening(partialTicks);
        HeadPitch = Math.Max(pitch, opening * OpenPitch);
        TongueLength = Math.Max(length, opening * OpenTongue);
        BoxPlace = way.Normalize() * distance - new Vector3d(0.0, isSending ? Hang : 0.0, 0.0);
    }

    internal float HeadPitch { get; }
    internal float TonguePitch { get; }
    internal float TongueLength { get; }
    internal float BoxScale { get; }
    internal Vector3d BoxPlace { get; }

    private static float GetBump(float value) => Math.Max(0.0f, 1.0f - MathF.Pow(value - 1.0f, 4.0f));
}
