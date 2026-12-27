using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Generators.Wheels;

public sealed class LargeWaterWheelBlock : AxisKineticBlock
{
    private static readonly BooleanProperty s_extension = new("extension");

    public LargeWaterWheelBlock() : base(Material.Wood)
    {
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.Y).SetValue(s_extension, false));
    }

    internal override (float From, float To) SpinRing => (2.25f, 2.5f);

    internal static bool IsExtension(BlockState state) => state.GetValue(s_extension);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateRotation.LargeWaterWheelType.Instantiate();
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        return Extend(level, pos, state);
    }

    public override bool CanStand(Level level, BlockPos pos, BlockState state)
    {
        DirectionAxis axis = GetRotationAxis(state);
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis)
                continue;
            BlockPos edge = pos.Relative(side);
            if (!IsReplaceable(level, edge) || !IsReplaceable(level, edge.Relative(AxisMath.Turn(side, axis))))
                return false;
        }

        return true;
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return WheelWood.TryApply(level, pos, player, hand);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        ScheduleCheck(level, pos);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not LargeWaterWheelBlockEntity wheel)
            return;
        BlockState extended = Extend(level, pos, state);
        if (extended != state)
            wheel.Switch(extended);
        ScheduleCheck(level, pos);
    }

    internal void ScheduleCheck(Level level, BlockPos pos)
    {
        if (!level.IsClientSide && !level.IsBlockToBeTickedAt(pos, this))
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        DirectionAxis axis = GetRotationAxis(state);
        foreach (Direction side in Direction.Values)
        {
            if (side.Axis == axis)
                continue;
            BlockPos edge = pos.Relative(side);
            Direction next = AxisMath.Turn(side, axis);
            if (Fill(level, edge, side) && Fill(level, edge.Relative(next), next))
                continue;
            level.DestroyBlock(pos, false);
            return;
        }

        if (level.GetBlockEntity(pos) is LargeWaterWheelBlockEntity wheel)
            wheel.MarkFlowChanged();
    }

    private static bool Fill(Level level, BlockPos pos, Direction outwards)
    {
        BlockState needed = CreateRotation.WheelStructure.GetState(outwards.GetOpposite());
        if (level.GetBlockState(pos) == needed)
            return true;
        if (!IsReplaceable(level, pos))
            return false;
        level.SetBlockAndUpdate(pos, needed);
        return true;
    }

    private static bool IsReplaceable(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock().MayReplaceWithPlace(level, pos);
    }

    private BlockState Extend(Level level, BlockPos pos, BlockState state)
    {
        Direction behind = AxisMath.Positive(GetRotationAxis(state)).GetOpposite();
        return state.SetValue(s_extension, level.GetBlockState(pos.Relative(behind)).GetBlock() == this);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, s_extension }, 2);
    }
}
