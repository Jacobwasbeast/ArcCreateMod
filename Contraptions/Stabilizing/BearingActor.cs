using ArcCreate.Contraptions.Actors;

namespace ArcCreate.Contraptions.Stabilizing;

internal sealed class BearingActor : ActorBehaviour
{
    public override bool CanBeSwitched => false;

    public override bool DrawsItself => true;
}
