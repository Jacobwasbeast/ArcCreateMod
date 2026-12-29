using ArcCreate.Belts;
using ArcCreate.Fluids.Pipes;
using ArcCreate.Logistics.Funnels;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.Detectors;

public sealed class SmartObserverBlock : DetectorBlock
{
    public SmartObserverBlock() : base(false, Powered)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static BlockState SetPowered(BlockState state, bool isPowered) => state.SetValue(Powered, isPowered);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateDetectors.ObserverType.Instantiate();

    public override bool ConnectsToRedstone(BlockState state, Direction direction)
    {
        return direction != null && direction != FacingOf(state).GetOpposite();
    }

    public override bool IsSignalSource(BlockState state) => IsPowered(state);

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return IsPowered(state) && direction != TargetOf(state).GetOpposite() ? FullSignal : 0;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        level.SetBlockAndUpdate(pos, SetPowered(state, false));
    }

    internal static void OnFunnelMoved(Level level, BlockPos funnel, ItemInstance stack)
    {
        foreach (Direction side in Direction.Values)
        {
            BlockPos pos = funnel.Relative(side);
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() is SmartObserverBlock && TargetOf(state) == side.GetOpposite() &&
                level.GetBlockEntity(pos) is SmartObserverBlockEntity observer)
                observer.OnFunnelMoved(stack);
        }
    }

    protected override bool CanWatch(Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is IItemCarrier or IPipe or FunnelBlockEntity || base.CanWatch(level, pos);
    }
}
