using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public class KineticItem : BlockItem
{
    private readonly KineticBlock _block;

    public KineticItem(KineticBlock block) : base(block)
    {
        _block = block;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockPos place = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        BlockState state = _block.GetStateForPlacement(level, place, direction, hitX, hitY, hitZ, 0, player);
        return _block.CanStand(level, place, state)
            ? base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate)
            : InteractionResult.Fail;
    }
}
