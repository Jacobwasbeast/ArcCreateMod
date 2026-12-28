using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public sealed class AlignedItem : KineticItem
{
    private readonly FacingKineticBlock _block;

    public AlignedItem(FacingKineticBlock block) : base(block)
    {
        _block = block;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        return AlignedPlacement.IsWanted(player, level, pos, _block)
            ? AlignedPlacement.Place(player, level, pos, hand, state, FacingKineticBlock.FacingOf(state).Axis,
                (hitX, hitY, hitZ), simulate)
            : base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
    }
}
