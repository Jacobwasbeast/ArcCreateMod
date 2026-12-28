using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Equipment.Blueprints;

internal sealed class BlueprintItem : Item
{
    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        ItemInstance stack = player.GetItemInHand(hand);
        BlockPos at = pos.Relative(direction);
        if (!player.MayUseItemAt(at, direction, stack))
            return InteractionResult.Fail;
        var blueprint = new BlueprintEntity(level, at, direction,
            direction.Axis == DirectionAxis.Y ? player.GetDirection() : Direction.Down);
        if (!blueprint.Survives())
            return simulate ? InteractionResult.Fail : InteractionResult.Success;
        if (simulate)
            return InteractionResult.Success;
        if (!level.IsClientSide)
        {
            if (!level.AddEntity(blueprint))
                return InteractionResult.Fail;
            blueprint.PlayPlacementSound();
        }

        stack.Shrink(1);
        return InteractionResult.Success;
    }
}
