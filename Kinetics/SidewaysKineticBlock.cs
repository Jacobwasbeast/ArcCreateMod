using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public abstract class SidewaysKineticBlock : FacingKineticBlock
{
    protected SidewaysKineticBlock(Material material) : base(material)
    {
    }

    internal static BooleanProperty AlongFirst { get; } = new("axis_along_first");

    public override DirectionAxis GetRotationAxis(BlockState state)
    {
        return AxisMath.Across(FacingOf(state).Axis, state.GetValue(AlongFirst));
    }

    internal DirectionAxis GetCrossAxis(BlockState state)
    {
        DirectionAxis facing = FacingOf(state).Axis;
        DirectionAxis rotation = GetRotationAxis(state);
        foreach (DirectionAxis axis in DirectionAxis.Values)
            if (axis != facing && axis != rotation)
                return axis;
        return facing;
    }

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    protected virtual bool PrefersCross(Level level, BlockPos pos, Direction side) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction look = Direction.FromVec3(placer.GetViewVector(1.0f));
        Direction facing = placer.IsSneaking() ? look : look.GetOpposite();
        return Place(level, pos, facing, placer.GetDirection().Axis == DirectionAxis.X);
    }

    protected BlockState Place(Direction facing, bool alongFirst)
    {
        return DefaultBlockState.SetValue(Facing, facing).SetValue(AlongFirst, alongFirst);
    }

    protected BlockState Place(Level level, BlockPos pos, Direction facing, bool alongFirst)
    {
        return Place(facing, facing.Axis == DirectionAxis.Y
            ? PlaceFlat(level, pos, alongFirst)
            : PlaceUpright(level, pos, facing.Axis));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        bool isQuarterTurn = rotation.Rotate(Direction.North).Axis == DirectionAxis.X;
        return base.Rotate(state, rotation).SetValue(AlongFirst, state.GetValue(AlongFirst) != isQuarterTurn);
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        bool swaps = around == DirectionAxis.Y || FacingOf(state).Axis == around;
        return base.GetTurned(state, around).SetValue(AlongFirst, state.GetValue(AlongFirst) != swaps);
    }

    private bool PlaceUpright(Level level, BlockPos pos, DirectionAxis facing)
    {
        Direction right = facing == DirectionAxis.X ? Direction.South : Direction.East;
        bool isDecided = PrefersShaft(level, pos, Direction.UP) || PrefersShaft(level, pos, Direction.Down) ||
                         PrefersCross(level, pos, right) || PrefersCross(level, pos, right.GetOpposite());
        return isDecided == (facing == DirectionAxis.X);
    }

    private bool PlaceFlat(Level level, BlockPos pos, bool alongFirst)
    {
        DirectionAxis preferred = null;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
        {
            if (!PrefersShaft(level, pos, side) && !PrefersCross(level, pos, side.GetClockWise()))
                continue;
            if (preferred != null && preferred != side.Axis)
                return alongFirst;
            preferred = side.Axis;
        }

        return preferred == null ? alongFirst : preferred == DirectionAxis.X;
    }

    private static bool PrefersShaft(Level level, BlockPos pos, Direction side)
    {
        BlockState state = level.GetBlockState(pos.Relative(side));
        return state.GetBlock() is KineticBlock block && block.HasShaftTowards(state, side.GetOpposite());
    }
}
