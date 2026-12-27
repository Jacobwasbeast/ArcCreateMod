using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Chassis;

public sealed class LinearChassisBlock : ChassisBlock
{
    private static readonly AbstractProperty<bool> s_top =
        (AbstractProperty<bool>)BooleanProperty.Create("sticky_top");

    private static readonly AbstractProperty<bool> s_bottom =
        (AbstractProperty<bool>)BooleanProperty.Create("sticky_bottom");

    public LinearChassisBlock() : base(AxisProperty, s_top, s_bottom)
    {
    }

    internal static bool IsSameRow(BlockState state, BlockState other)
    {
        return state.GetBlock() == other.GetBlock() && AxisOf(state) == AxisOf(other);
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateChassis.LinearType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        if (placer.IsSneaking())
            return base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        BlockState against = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        return DefaultBlockState.SetValue(AxisProperty,
            against.GetBlock() is LinearChassisBlock
                ? AxisOf(against)
                : Direction.FromVec3(placer.GetViewVector(1.0f)).Axis);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || AxisMath.Straight(fromPos - pos) is not { } side ||
            FindSide(AxisOf(state), side) is not { } property || !state.GetValue(property) ||
            !IsSameRow(state, level.GetBlockState(fromPos)))
            return;
        level.SetBlockAndUpdate(pos, state.SetValue(property, false));
    }

    protected override AbstractProperty<bool> FindSide(DirectionAxis axis, Direction side)
    {
        if (side.Axis != axis)
            return null;
        return side.AxisDirection == AxisDirection.Positive ? s_top : s_bottom;
    }

    protected override bool AcceptsSlime(Level level, BlockPos pos, BlockState state, Direction side)
    {
        return !IsSameRow(state, level.GetBlockState(pos.Relative(side)));
    }
}
