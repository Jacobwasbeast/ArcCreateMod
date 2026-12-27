using ArcCreate.Contraptions.Geometry;
using ArcCreate.Ponder.Playback;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Levels;

namespace ArcCreate.Ponder.Elements;

internal sealed class ParrotElement : EntityElement
{
    private const float FirstYaw = 180.0f;
    private const int Colours = 5;

    internal ParrotElement(Vector3d place, ParrotPose pose) : base(place)
    {
        Pose = pose;
    }

    internal ParrotPose Pose { get; set; }

    protected override Entity Create(Level level)
    {
        var parrot = new Parrot(level) { YRot = FirstYaw, YRotO = FirstYaw };
        parrot.SetVariant(level.Random.NextInt(Colours));
        return parrot;
    }

    protected override void Act(SceneStage stage)
    {
        var parrot = (Parrot)Entity;
        parrot.OFlap = parrot.Flap;
        parrot.OFlapSpeed = parrot.FlapSpeed;
        parrot.RecordPlayingNearby = false;
        Pose.Tick(stage, parrot);
        parrot.YHeadRotO = parrot.YRotO;
        parrot.YHeadRot = parrot.YRot;
        parrot.YBodyRotO = parrot.YRotO;
        parrot.YBodyRot = parrot.YRot;
    }
}
