using ArcCreate.Contraptions;
using ArcCreate.Contraptions.Interactions;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;

namespace ArcCreate.Decoration.Doors;

internal sealed class SlidingDoorInteraction : DoorInteraction
{
    protected override void Switch(ContraptionEntity entity, MovedBlock block, Player player)
    {
        base.Switch(entity, block, player);
        var door = (SlidingDoorBlock)block.State.GetBlock();
        BlockPos beside = SlidingDoorBlock.GetBeside(block.Pos, block.State);
        if (entity.Contraption.Blocks.TryGetValue(beside, out MovedBlock pair) && door.IsPair(block.State, pair.State))
            SetOpen(entity, pair, block.State.GetValue(DoorBlock.Open));
    }
}
