using System.Collections.Generic;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Contraptions.Interactions;

public abstract class MovedInteraction
{
    private static readonly Dictionary<Block, MovedInteraction> s_interactions = new();

    public static void Register(Block block, MovedInteraction interaction) => s_interactions[block] = interaction;

    public static MovedInteraction Of(BlockState state)
    {
        return s_interactions.TryGetValue(state.GetBlock(), out MovedInteraction interaction) ? interaction
            : GameInteractions.Find(state.GetBlock());
    }

    public virtual string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player)
    {
        return StringId.TooltipsUse;
    }

    public virtual void Touch(ContraptionEntity entity, MovedBlock block, Entity other)
    {
    }

    public abstract bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand);
}
