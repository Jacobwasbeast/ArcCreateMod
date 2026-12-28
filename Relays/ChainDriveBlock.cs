using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Relays;

public class ChainDriveBlock : AxisKineticBlock
{
    public ChainDriveBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Part, ChainDrivePart.None).SetValue(AlongFirst, false));
    }

    protected static EnumProperty<ChainDrivePart> Part { get; } = new("part", typeof(ChainDrivePart),
        ChainDrivePart.All);

    protected static BooleanProperty AlongFirst => SidewaysKineticBlock.AlongFirst;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.ChainDriveType.Instantiate();

    internal static bool IsLinked(BlockState from, BlockState to, Direction side)
    {
        return ChainAxisOf(to) == side.Axis && IsChained(from, side);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        DirectionAxis look = Direction.FromVec3(placer.GetViewVector(1.0f)).Axis;
        DirectionAxis axis = placer.IsSneaking() ? look : FindShaft(level, pos)?.Axis ?? look;
        return FindJoined(level, pos, axis);
    }

    protected override BlockState FindTurned(Level level, BlockPos pos, BlockState state, Direction face)
    {
        DirectionAxis around = state.GetValue(Part) == ChainDrivePart.None ? face.Axis : ChainAxisOf(state);
        return FindJoined(level, pos, GetTurned(state, around).GetValue(Axis));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || AxisMath.Straight(fromPos - pos) is not { } side)
            return;
        BlockState joined = Join(state, side, level.GetBlockState(fromPos));
        if (joined != state)
            level.SetBlock(pos, joined, UpdateAll, false);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        Direction chain = rotation.Rotate(AxisMath.Positive(ChainAxisOf(state)));
        DirectionAxis shaft = rotation.Rotate(AxisMath.Positive(state.GetValue(Axis))).Axis;
        BlockState turned = AxisMath.IsPositive(chain) ? state : Reverse(state);
        return turned.SetValue(Axis, shaft).SetValue(AlongFirst, AxisMath.Across(shaft, true) == chain.Axis);
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return AxisMath.IsPositive(mirror.Apply(AxisMath.Positive(ChainAxisOf(state)))) ? state : Reverse(state);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, Part, AlongFirst }, 3);
    }

    protected virtual BlockState FindJoined(Level level, BlockPos pos, DirectionAxis axis)
    {
        BlockState state = DefaultBlockState.SetValue(Axis, axis);
        foreach (Direction side in Direction.Values)
            state = Join(state, side, level.GetBlockState(pos.Relative(side)));
        return state;
    }

    private static DirectionAxis ChainAxisOf(BlockState state)
    {
        return AxisMath.Across(state.GetValue(Axis), state.GetValue(AlongFirst));
    }

    private static bool IsChained(BlockState state, Direction side)
    {
        return ChainAxisOf(state) == side.Axis && state.GetValue(Part).Goes(AxisMath.IsPositive(side));
    }

    private static BlockState Reverse(BlockState state) => state.SetValue(Part, state.GetValue(Part).Reversed);

    private static BlockState Join(BlockState state, Direction side, BlockState beside)
    {
        DirectionAxis axis = state.GetValue(Axis);
        ChainDrivePart part = state.GetValue(Part);
        if (side.Axis == axis || part != ChainDrivePart.None && ChainAxisOf(state) != side.Axis)
            return state;
        bool isForward = AxisMath.IsPositive(side);
        if (beside.GetBlock() is not ChainDriveBlock)
            return state.SetValue(Part, part.With(isForward, false));
        if (beside.GetValue(Axis) == side.Axis ||
            beside.GetValue(Part) != ChainDrivePart.None && ChainAxisOf(beside) != side.Axis)
            return state;
        return state.SetValue(Part, part.With(isForward, true))
            .SetValue(AlongFirst, AxisMath.Across(axis, true) == side.Axis);
    }
}
