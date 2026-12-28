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

    public override bool ConnectsToDust(BlockState state, Direction direction) => direction.Axis.IsHorizontal();

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool isBackPowered = IsPowered(state);
        bool isSidePowered = state.GetValue(PoweredSide);
        bool hasBack = HasInput(level, pos, state);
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

    protected override bool CanSwitch(BlockState state) => IsPowered(state) == state.GetValue(PoweredSide);

    protected override void Notice(Level level, BlockPos pos, BlockState state)
    {
        bool isBackPowered = IsPowered(state);
        bool isSidePowered = state.GetValue(PoweredSide);
        if (isBackPowered != HasInput(level, pos, state) || isSidePowered != HasSideInput(level, pos, state))
            Schedule(level, pos, state, isBackPowered || isSidePowered);
    }

    private static bool HasSideInput(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = FacingOf(state);
        return HasInput(level, pos, facing.GetClockWise()) || HasInput(level, pos, facing.GetCounterClockWise());
    }
}
