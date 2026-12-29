using ArcCreate.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.Diodes;

public sealed class PoweredLatchBlock : GateBlock
{
    public PoweredLatchBlock() : base(PoweredSide)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(PoweredSide, false));
    }

    private static AbstractProperty<bool> PoweredSide { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered_side");

    protected override int Delay => 1;

    public override bool ConnectsToRedstone(BlockState state, Direction direction)
    {
        return direction != null && direction.Axis.IsHorizontal();
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool isBackPowered = IsPowered(state);
        bool isSidePowered = state.GetValue(PoweredSide);
        bool hasBack = ShouldTurnOn(level, pos, state);
        bool hasSide = HasSideInput(level, pos, state);
        BlockState changed = state;
        if (isBackPowered != hasBack)
        {
            changed = changed.SetValue(Powered, hasBack);
            if (hasBack || isSidePowered)
                changed = changed.SetValue(Powering, hasBack);
        }

        if (isSidePowered != hasSide)
        {
            changed = changed.SetValue(PoweredSide, hasSide);
            if (hasSide || isBackPowered)
                changed = changed.SetValue(Powering, !hasSide);
        }

        if (changed != state)
            Change(level, pos, changed);
    }

    public override void CheckTickOnNeighbor(Level level, BlockPos pos, BlockState state)
    {
        bool isBackPowered = IsPowered(state);
        bool isSidePowered = state.GetValue(PoweredSide);
        if (isBackPowered != ShouldTurnOn(level, pos, state) || isSidePowered != HasSideInput(level, pos, state))
            Schedule(level, pos, state, isBackPowered || isSidePowered);
    }

    protected override bool CanSwitch(BlockState state) => IsPowered(state) == state.GetValue(PoweredSide);

    private static bool HasSideInput(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = HorizontalBlock.FacingOf(state);
        return HasInput(level, pos, facing.GetClockWise()) || HasInput(level, pos, facing.GetCounterClockWise());
    }

    private static bool HasInput(Level level, BlockPos pos, Direction side)
    {
        BlockPos beside = pos.Relative(side);
        if (level.GetSignal(beside, side) > 0)
            return true;
        BlockState neighbour = level.GetBlockState(beside);
        return neighbour.GetBlock() == Blocks.RedstoneWire && neighbour.GetValue(RedStoneWireBlock.Power) > 0;
    }
}
