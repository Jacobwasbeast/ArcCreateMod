using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Sails;

public sealed class SailItem : BlockItem
{
    private readonly SailBlock _sail;

    public SailItem(SailBlock sail) : base(sail)
    {
        _sail = sail;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        BlockState state = level.GetBlockState(pos);
        if (player.IsSneaking() || state.GetBlock() is not SailBlock)
            return base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        Direction facing = TurnableBlock.FacingOf(state);
        return AlignedPlacement.Place(player, level, pos, hand,
            _sail.DefaultBlockState.SetValue(TurnableBlock.Facing, facing), facing.Axis, (hitX, hitY, hitZ), simulate);
    }
}
