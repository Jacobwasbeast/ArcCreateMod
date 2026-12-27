using ArcCreate.Burners;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Trains.Carriages;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Trains.Schedules;

internal sealed class BurnerConductorInteraction : MovedInteraction
{
    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player)
    {
        return FindSides(entity, block) is { } sides
            ? Conductors.GetPrompt(player, (CarriageEntity)entity, sides)
            : null;
    }

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        return FindSides(entity, block) is { } sides && Conductors.Use(player, hand, (CarriageEntity)entity, sides);
    }

    private static DriverSides? FindSides(ContraptionEntity entity, MovedBlock block)
    {
        return entity.Contraption is CarriageContraption contraption && entity is CarriageEntity &&
               BurnerBlock.HeatOf(block.State) != HeatLevel.None
            ? contraption.FindControls(block.Pos)
            : null;
    }
}
