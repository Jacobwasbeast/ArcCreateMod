using ArcCreate.Logistics;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Redstone.Detectors;

public sealed class ThresholdSwitchBlock : DetectorBlock
{
    internal const int MostShown = 5;

    public ThresholdSwitchBlock() : base(true, Shown)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Shown, 0));
    }

    private static AbstractProperty<int> Shown { get; } =
        (AbstractProperty<int>)IntegerProperty.Create("level", 0, MostShown);

    internal static BlockState SetShown(BlockState state, int shown) => state.SetValue(Shown, shown);

    internal static bool IsCounted(Level level, BlockPos pos)
    {
        return level.GetBlockState(pos).GetBlock() is not IPassingItems;
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateDetectors.ThresholdType.Instantiate();

    public override bool ConnectsToRedstone(BlockState state, Direction direction)
    {
        return direction != null && direction.GetOpposite() != TargetOf(state);
    }

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return direction != TargetOf(state).GetOpposite() &&
               levelSource.GetBlockEntity(pos) is ThresholdSwitchBlockEntity { IsPowered: true }
            ? FullSignal
            : 0;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.GetBlockEntity(pos) is ThresholdSwitchBlockEntity threshold)
            threshold.UpdatePower();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide))
            return true;
        if (player.GetItemInHand(hand).GetItem() is WrenchItem || !SettingRights.MayChange(player))
            return false;
        if (level.IsClientSide)
            ThresholdChannel.Open(player, pos);
        return true;
    }

    protected override bool CanWatch(Level level, BlockPos pos)
    {
        return (IsCounted(level, pos) || StoredFluids.ExistAt(level, pos)) && base.CanWatch(level, pos);
    }
}
