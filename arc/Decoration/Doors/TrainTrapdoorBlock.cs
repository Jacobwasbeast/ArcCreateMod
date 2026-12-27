using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util;
using ConsolesForever.Util.Text;

namespace ArcCreate.Decoration.Doors;

public sealed class TrainTrapdoorBlock : TrapDoorBlock, IWrenchable
{
    public TrainTrapdoorBlock() : base(Material.Metal)
    {
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        return tooltipData.UseBlock || tooltipData.UseItemOnBlock
            ? StringId.TooltipsUse
            : base.GetInteractTooltip(tooltipData);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (level.IsClientSide)
            return true;
        state = state.Cycle(Open);
        level.SetBlock(pos, state, UpdateClients, false);
        PlaySound(null, level, pos, state.GetValue(Open));
        return true;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return face.Axis == DirectionAxis.Y &&
               level.SetBlock(pos, state.SetValue(Facing, state.GetValue(Facing).GetClockWise()), UpdateAll, false);
    }

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        BlockState beside = levelSource.GetBlockState(pos.Relative(direction));
        return !(beside.GetBlock() == this && IsJoined(state, beside, direction)) &&
               base.ShouldRenderFace(state, levelSource, pos, direction);
    }

    internal static bool IsJoined(BlockState state, BlockState other, Direction direction)
    {
        bool open = state.GetValue(Open);
        Direction facing = state.GetValue(Facing);
        if (open != other.GetValue(Open))
            return false;
        if (!open && state.GetValue(Half) == other.GetValue(Half))
            return direction.Axis != DirectionAxis.Y;
        if (!open)
            return direction.Axis == DirectionAxis.Y;
        if (facing.GetOpposite() == other.GetValue(Facing) && direction.Axis == facing.Axis)
            return true;
        return facing == other.GetValue(Facing) && direction.Axis != facing.Axis;
    }
}
