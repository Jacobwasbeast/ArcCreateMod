using System;
using ArcCreate.Decoration;
using ArcCreate.Redstone.DisplayLinks.Sources;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using DirectionalBlock = ArcCreate.Decoration.DirectionalBlock;

namespace ArcCreate.Redstone.DisplayLinks;

public sealed class DisplayLinkBlock : DirectionalBlock, IEntityBlock
{
    private static readonly DirectionalBoxes s_boxes = new((1.0, 0.0, 1.0, 15.0, 6.0, 15.0),
        (3.0, 5.0, 3.0, 13.0, 9.0, 13.0));

    public DisplayLinkBlock() : base(Material.Metal, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static void Notify(Level level, BlockPos source) => Visit(level, source, link => link.Refresh());

    internal static void Visit(Level level, BlockPos source, Action<DisplayLinkBlockEntity> visit)
    {
        if (level.IsClientSide)
            return;
        foreach (Direction side in Direction.Values)
        {
            BlockPos pos = source.Relative(side);
            BlockState state = level.GetBlockState(pos);
            if (state.GetBlock() is DisplayLinkBlock && FacingOf(state) == side &&
                level.GetBlockEntity(pos) is DisplayLinkBlockEntity { Source: not null } link)
                visit(link);
        }
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateDisplayLinks.LinkType.Instantiate();

    public override int GetRenderLayer() => RenderLayers.Translucent;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = Face(direction);
        return state.SetValue(Powered, HasSignal(level, pos, state));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not DisplayLinkBlockEntity link)
            return;
        if (fromPos == link.SourcePos && link.Source is RedstonePowerSource)
            link.Refresh();
        bool isPowered = HasSignal(level, pos, state);
        if (isPowered == IsPowered(state))
            return;
        level.SetBlock(pos, state.SetValue(Powered, isPowered), UpdateClients, false);
        if (!isPowered)
            link.Restart();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as DisplayLinkBlockEntity)?.Gauges.DisconnectAll();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking() || player.GetItemInHand(hand).GetItem() is WrenchItem)
            return false;
        if (level.IsClientSide)
            DisplayLinkChannel.Open(player, pos);
        return true;
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes.Get(FacingOf(state));

    private static bool HasSignal(Level level, BlockPos pos, BlockState state)
    {
        foreach (Direction side in Direction.Values)
            if (side != FacingOf(state).GetOpposite() && level.GetSignal(pos.Relative(side), side) != 0)
                return true;
        return false;
    }
}
