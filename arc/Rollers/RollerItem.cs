using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Rollers;

public sealed class RollerItem : BlockItem
{
    public RollerItem(RollerBlock block) : base(block)
    {
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        if (AlignedPlacement.IsWanted(player, level, pos, Block))
            return AlignedPlacement.Extend(player, level, pos, hand, RollerBlock.RowOf, (hitX, hitY, hitZ), simulate);
        BlockPos place = level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos)
            ? pos
            : pos.Relative(direction);
        BlockPos below = place.Below();
        BlockState ground = level.GetBlockState(below);
        return ground.GetBlockFaceShape(level, below, Direction.UP) == BlockFaceShape.Solid
            ? base.UseOn(player, level, place.Above(), hand, direction, hitX, hitY, hitZ, simulate)
            : base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
    }
}
