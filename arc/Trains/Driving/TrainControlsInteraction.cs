using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Trains.Carriages;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Server.Players;

namespace ArcCreate.Trains.Driving;

internal sealed class TrainControlsInteraction : MovedInteraction
{
    private const string DriveKey = "tooltip.arccreate.train_drive";

    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player)
    {
        if (!CanDrive(entity) || player.GetMainHandItem().GetItem() is WrenchItem)
            return null;
        return DriveSession.Find((CarriageEntity)entity, block.Pos) == null ? DriveKey : DrivePrompts.StopKey;
    }

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        if (!CanDrive(entity) || player.GetItemInHand(hand).GetItem() is WrenchItem)
            return false;
        if (player is ServerPlayer driver)
            TrainDrivers.Toggle(driver, (CarriageEntity)entity, block.Pos);
        return true;
    }

    private static bool CanDrive(ContraptionEntity entity)
    {
        return entity is CarriageEntity { Carriage.Train.IsDerailed: false };
    }
}
