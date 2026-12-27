using Arc.Api.Entity;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Bearings;
using ArcCreate.Contraptions.Movement;
using ConsolesForever.Entities;

namespace ArcCreate.Contraptions.Stabilizing;

internal static class CreateStabilizing
{
    internal static EntityType<StabilizedContraptionEntity> EntityType { get; private set; }

    internal static void Register(MechanicalBearingBlock bearing)
    {
        ContraptionTypes.Register(StabilizedContraption.Id, () => new StabilizedContraption());
        EntityType = CreateContraptions.AddMover("stabilized_contraption",
            level => new StabilizedContraptionEntity(level));
        BlockMovement.Register(bearing, new StabilizingMovement());
        ActorBehaviour.Register(bearing, new BearingActor());
    }
}
