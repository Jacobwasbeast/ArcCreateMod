using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Contraptions.Controls;

internal sealed class ControlsInteraction : MovedInteraction
{
    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player)
    {
        return Find(entity, block) is { } context ? entity.Contraption.Controls.GetPrompt(context) : null;
    }

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (Find(entity, block) is not { } context)
            return false;
        entity.Contraption.Controls.Use(context, player);
        return true;
    }

    private static ActorContext Find(ContraptionEntity entity, MovedBlock block)
    {
        return entity.Contraption.FindActor(block.Pos) is { Level: not null } context ? context : null;
    }
}
