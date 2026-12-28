using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Interactions;
using ArcCreate.Contraptions.Riding;
using ArcCreate.Wrenches;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Decoration.Seats;

internal sealed class SeatInteraction : MovedInteraction
{
    public override string GetPrompt(ContraptionEntity entity, MovedBlock block, Player player)
    {
        return player.IsPassenger() ? null : StringId.TooltipsSit;
    }

    public override bool Use(ContraptionEntity entity, MovedBlock block, Player player, InteractionHand hand)
    {
        ContraptionSeats seats = entity.Contraption.Seats;
        if (player.GetItemInHand(hand).GetItem() is WrenchItem || player.IsPassenger() ||
            seats.FindRider(block.Pos) is { } rider && rider is Player)
            return false;
        if (entity.Level.IsClientSide)
            return true;
        seats.FindRider(block.Pos)?.StopRiding();
        seats.Sit(SeatBlock.FindLeashed(entity.Level, player) ?? player, block.Pos);
        return true;
    }

    public override void Touch(ContraptionEntity entity, MovedBlock block, Entity other)
    {
        if (SeatBlock.CanSeat(other))
            entity.Contraption.Seats.Sit(other, block.Pos);
    }
}
