using ArcCreate.Kinetics;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Generators.Wheels;

public sealed class LargeWheelItem : KineticItem
{
    private const string NoSpaceKey = "create.large_water_wheel.not_enough_space";
    private readonly LargeWaterWheelBlock _wheel;

    public LargeWheelItem(LargeWaterWheelBlock wheel) : base(wheel)
    {
        _wheel = wheel;
    }

    public override InteractionResult UseOn(Player player, Level level, BlockPos pos, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool simulate)
    {
        InteractionResult result =
            base.UseOn(player, level, pos, hand, direction, hitX, hitY, hitZ, simulate);
        if (result != InteractionResult.Fail)
            return result;
        BlockPos place = IsReplaceable(level, pos) ? pos : pos.Relative(direction);
        BlockState state = _wheel.GetStateForPlacement(level, place, direction, hitX, hitY, hitZ, 0, player);
        BlockPos further = place.Relative(direction);
        if (direction.Axis != _wheel.GetRotationAxis(state) && IsReplaceable(level, further))
            result = base.UseOn(player, level, further, hand, direction, hitX, hitY, hitZ, simulate);
        if (result == InteractionResult.Fail && level.IsClientSide && !simulate)
            player.DisplayClientMessage(NoSpaceKey, true);
        return result;
    }

    private static bool IsReplaceable(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos);
    }
}
