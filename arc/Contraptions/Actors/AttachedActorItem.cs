using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Actors;

public sealed class AttachedActorItem : BlockItem
{
    public AttachedActorItem(AttachedActorBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockPos place = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        return Block.CanSurvive(level, place,
            Block.GetStateForPlacement(level, place, direction, hitX, hitY, hitZ, 0, player))
            ? base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate)
            : InteractionResult.Fail;
    }
}
