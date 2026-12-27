using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Actors;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Networking;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;

namespace ArcCreate.Deployers;

internal sealed class DeployerInteraction : MovedInteraction
{
    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (entity.Contraption.FindActor(block.Pos) is not { Level: not null } actor)
            return false;
        if (entity.Level.IsClientSide)
            return true;
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is WrenchItem)
            ChangeMode(entity, block);
        else
            Swap(actor, player, hand, held);
        return true;
    }

    private static void ChangeMode(ContraptionEntity entity, MovedBlock block)
    {
        DeployerMode mode = MovedDeployer.GetMode(block.Data) == DeployerMode.Punch
            ? DeployerMode.Use
            : DeployerMode.Punch;
        MovedDeployer.SetMode(block.Data, mode);
        MovedDeployer.SetMode(block.ClientData, mode);
        ContraptionPackets.SendBlockData(entity, block);
    }

    private static void Swap(ActorContext actor, Player player, InteractionHand hand, ItemInstance held)
    {
        DeployerHand deployer = MovedDeployer.Of(actor).Hand;
        ItemInstance given = deployer.Held;
        deployer.Held = held.Copy();
        player.SetItemInHand(hand, given.Copy());
    }
}
