using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Decoration.Palettes;

public sealed class JoinedPillarBlock : RotatedPillarBlock
{
    private const int LongestColumn = 1000;
    private const int SettleDelay = 1;

    public JoinedPillarBlock(Material material) : base(material)
    {
        StoresAllStates = true;
        DerivedInit();
        BlockState state = StateDefinition.Any().SetValue(RotatedPillarBlockAxisProperty, DirectionAxis.Y);
        foreach (AbstractProperty<bool> side in Sides)
            state = state.SetValue(side, false);
        RegisterDefaultState(state);
    }

    private static AbstractProperty<bool>[] Sides { get; } =
    {
        (AbstractProperty<bool>)BooleanProperty.Create("south"), (AbstractProperty<bool>)BooleanProperty.Create("west"),
        (AbstractProperty<bool>)BooleanProperty.Create("north"), (AbstractProperty<bool>)BooleanProperty.Create("east")
    };

    internal static bool IsJoined(BlockState state, Direction side)
    {
        DirectionAxis axis = state.GetValue(RotatedPillarBlockAxisProperty);
        return side.Axis != axis && state.GetValue(FindSide(axis, side));
    }

    public override DirectionAxis GetAxis(BlockState state) => state.GetValue(RotatedPillarBlockAxisProperty);

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        Property[] properties = { RotatedPillarBlockAxisProperty, Sides[0], Sides[1], Sides[2], Sides[3] };
        return new BlockStateDefinition(this, properties, (uint)properties.Length);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        BlockState against = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        if (against.GetBlock() == this && (placer == null || !placer.IsSneaking()))
            state = state.SetValue(RotatedPillarBlockAxisProperty, GetAxis(against));
        return JoinColumn(level, pos, state);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        level.AddToTickNextTick(pos, this, SettleDelay);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.IsClientSide || state.GetBlock() != this)
            return;
        Direction start = AxisMath.Positive(GetAxis(state)).GetOpposite();
        if (!IsSameColumn(state, level.GetBlockState(pos.Relative(start))))
            level.SetBlock(pos, JoinColumn(level, pos, state), UpdateAll, false);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        Direction side = AxisMath.Straight(fromPos - pos);
        if (side == null)
            return;
        BlockState beside = level.GetBlockState(fromPos);
        BlockState settled;
        if (!IsSameColumn(state, beside))
            settled = Join(state, side, false);
        else if (side.Axis == GetAxis(state))
            settled = beside;
        else
            settled = Join(state, side, IsJoined(beside, side.GetOpposite()));
        if (settled != state)
            level.SetBlock(pos, settled, UpdateAll, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        Direction along = AxisMath.Positive(GetAxis(state));
        Rejoin(level, pos.Relative(along), state);
        Rejoin(level, pos.Relative(along.GetOpposite()), state);
        base.OnRemove(level, pos, state);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        DirectionAxis axis = GetAxis(state);
        BlockState turned = base.Rotate(state, rotation);
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis != axis)
                turned = Join(turned, rotation.Rotate(side), IsJoined(state, side));
        }

        return turned;
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        DirectionAxis axis = GetAxis(state);
        BlockState mirrored = state;
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis != axis)
                mirrored = Join(mirrored, mirror.Apply(side), IsJoined(state, side));
        }

        return mirrored;
    }

    private void Rejoin(Level level, BlockPos pos, BlockState removed)
    {
        BlockState beside = level.GetBlockState(pos);
        if (IsSameColumn(removed, beside))
            level.SetBlock(pos, JoinColumn(level, pos, beside), UpdateAll, false);
    }

    private BlockState JoinColumn(Level level, BlockPos pos, BlockState state)
    {
        DirectionAxis axis = GetAxis(state);
        Direction along = AxisMath.Positive(axis);
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis != axis)
                state = Join(state, side, MatchesAlong(level, pos, state, side, along) &&
                                          MatchesAlong(level, pos, state, side, along.GetOpposite()));
        }

        return state;
    }

    private bool MatchesAlong(Level level, BlockPos pos, BlockState state, Direction side, Direction along)
    {
        BlockPos current = pos;
        for (int i = 0; i < LongestColumn && level.HasChunkAt(current); i++)
        {
            bool isMine = current == pos || IsSameColumn(state, level.GetBlockState(current));
            bool isBeside = IsSameColumn(state, level.GetBlockState(current.Relative(side)));
            if (isMine != isBeside)
                return false;
            if (!isMine)
                return true;
            current = current.Relative(along);
        }

        return true;
    }

    private bool IsSameColumn(BlockState state, BlockState other)
    {
        return other.GetBlock() == this && GetAxis(state) == GetAxis(other);
    }

    private static BlockState Join(BlockState state, Direction side, bool isJoined)
    {
        DirectionAxis axis = state.GetValue(RotatedPillarBlockAxisProperty);
        return side.Axis == axis ? state : state.SetValue(FindSide(axis, side), isJoined);
    }

    private static AbstractProperty<bool> FindSide(DirectionAxis axis, Direction side)
    {
        Direction lying = side;
        if (axis == DirectionAxis.X && side.Axis == DirectionAxis.Y)
            lying = side == Direction.UP ? Direction.East : Direction.West;
        else if (axis == DirectionAxis.Z)
            lying = side.Axis == DirectionAxis.Y
                ? side == Direction.UP ? Direction.West : Direction.East
                : side.GetCounterClockWise();
        return Sides[lying.Data2D];
    }
}
