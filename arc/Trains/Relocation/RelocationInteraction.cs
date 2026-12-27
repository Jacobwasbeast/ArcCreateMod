using System;
using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Deployers;
using ArcCreate.Settings;
using ArcCreate.Trains.Carriages;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Trains.Relocation;

internal sealed class RelocationInteraction : MovedInteraction
{
    private const string Prompt = "tooltip.arccreate.relocate_train";

    private static readonly RelocationInteraction s_instance = new();

    private RelocationInteraction()
    {
    }

    internal static Action<Player, CarriageEntity> Start { get; set; } = (player, body) => { };

    internal static RelocationInteraction Find(Player player)
    {
        return player.GetMainHandItem().GetItem() is WrenchItem && SettingRights.MayChange(player) &&
               player is not DeployerPlayer
            ? s_instance
            : null;
    }

    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player) => Prompt;

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (entity.Level.IsClientSide)
            Start(player, (CarriageEntity)entity);
        return false;
    }
}
