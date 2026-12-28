using System;
using ArcCreate.Kinetics;
using ArcCreate.Ponder.Playback;
using ArcCreate.Contraptions.Geometry;
using ConsolesForever.Core;
using ConsolesForever.Entities.Mobs.Animals;

namespace ArcCreate.Ponder.Elements;

internal delegate void ParrotTick(SceneStage stage, Parrot parrot);

internal sealed class ParrotPose
{
    private const float TurnShare = 0.4f;
    private const float DanceTurn = 2.0f;
    private const float FlapPace = 15.0f;
    private const float FastestFlap = 8.0f;
    private const float DegreesPerTick = 0.3f;
    private const float HalfTurn = 180.0f;
    private const float QuarterTurn = 90.0f;

    private readonly ParrotTick _tick;

    private ParrotPose(ParrotTick tick)
    {
        _tick = tick;
    }

    internal static ParrotPose Dance { get; } = new((_, parrot) =>
    {
        parrot.RecordPlayingNearby = true;
        parrot.YRot -= DanceTurn;
    });

    internal static ParrotPose Flappy { get; } = new((stage, parrot) =>
    {
        double x = parrot.X - parrot.XOld;
        double y = parrot.Y - parrot.YOld;
        double z = parrot.Z - parrot.ZOld;
        float length = (float)Math.Sqrt(x * x + y * y + z * z);
        parrot.OnGround = false;
        parrot.FlapSpeed = length == 0.0f ? 0.0f : 1.0f;
        parrot.Flap += Math.Min(length * FlapPace, FastestFlap);
    });

    internal static ParrotPose FaceCursor { get; } = new((stage, parrot) =>
        Face(parrot, stage.Camera.GetYaw(1.0f), SceneCamera.Pitch));

    internal static ParrotPose FacePointOfInterest { get; } = new((stage, parrot) =>
    {
        double x = stage.PointOfInterest.X - parrot.X;
        double y = stage.PointOfInterest.Y - parrot.Y;
        double z = stage.PointOfInterest.Z - parrot.Z;
        Face(parrot, MathF.Atan2((float)z, (float)x) * HalfTurn / MathF.PI - QuarterTurn,
            -MathF.Atan2((float)y, MathF.Sqrt((float)(x * x + z * z))) * HalfTurn / MathF.PI);
    });

    internal static ParrotPose SpinOn(BlockPos pos) => new((stage, parrot) =>
    {
        if (stage.World.Stage.GetBlockEntity(pos) is KineticBlockEntity entity)
            parrot.YRot += entity.Speed * DegreesPerTick;
    });

    internal void Tick(SceneStage stage, Parrot parrot) => _tick(stage, parrot);

    private static void Face(Parrot parrot, float yaw, float pitch)
    {
        parrot.YRot = Angles.Between(parrot.YRot, yaw, TurnShare);
        parrot.XRot = Angles.Between(parrot.XRot, pitch, TurnShare);
    }
}
