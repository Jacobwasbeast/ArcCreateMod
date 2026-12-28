using ArcCreate.Decoration;
using ArcCreate.Notices;
using ArcCreate.Settings;
using ArcCreate.Stock.Links;
using ArcCreate.Stock.Networks;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Tickers;

public sealed class TickerBlock : HorizontalBlock, IEntityBlock
{
    private static readonly BoxSet s_boxes = new((1.0, 0.0, 1.0, 15.0, 4.0, 15.0), (2.0, 0.0, 2.0, 14.0, 16.0, 14.0));

    public TickerBlock() : base(Material.Glass, Facing)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Facing, Direction.North));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateStock.TickerType.Instantiate();

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction facing = placer.GetDirection();
        return DefaultBlockState.SetValue(Facing, placer.IsSneaking() ? facing : facing.GetOpposite());
    }

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.GetItemInHand(hand).GetItem() is LinkedItem or WrenchItem || !SettingRights.MayChange(player) ||
            level.GetBlockEntity(pos) is not TickerBlockEntity ticker)
            return false;
        if (level.IsClientSide)
            return true;
        if (!StockNetworks.MayUse(ticker.Network, player))
            PlayerNotice.Tell(player, LinkedItem.ProtectedKey);
        else if (ticker.HandOverPayments(player))
            return true;
        else if (StockKeepers.IsPresent(level, pos))
            TickerPackets.OpenCategories(player, pos);
        else
            PlayerNotice.Tell(player, "create.stock_ticker.keeper_missing");
        return true;
    }

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam)
    {
        base.TriggerEvent(state, level, pos, eventId, eventParam);
        return level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) == true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is TickerBlockEntity ticker)
            ticker.DropContents();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes;
}
