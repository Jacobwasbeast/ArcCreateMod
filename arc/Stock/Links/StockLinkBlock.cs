using System;
using ArcCreate.Decoration;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Stock.Links;

public sealed class StockLinkBlock : AttachedBlock, IEntityBlock
{
    private static readonly DirectionalBoxes s_boxes = new((1.0, 0.0, 1.0, 15.0, 5.0, 15.0));

    public StockLinkBlock() : base(Material.Metal, Powered)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    internal static int GetPower(Level level, BlockPos pos, BlockState state)
    {
        Direction back = OutwardOf(state).GetOpposite();
        int power = 0;
        foreach (Direction side in Direction.Values)
            if (side != back)
                power = Math.Max(power, level.GetSignal(pos.Relative(side), side));
        return power;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateStock.LinkType.Instantiate();

    public override int GetRenderLayer() => RenderLayers.Translucent;

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state) => true;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        if (FaceOf(state) == GrindstoneBlock.Ceiling)
            state = state.SetValue(Facing, FacingOf(state).GetOpposite());
        return state.SetValue(Powered, GetPower(level, pos, state) > 0);
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && placer is Player player &&
            level.GetBlockEntity(pos) is StockLinkBlockEntity link)
            link.SetOwner(player);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        int power = GetPower(level, pos, state);
        if (state.GetValue(Powered) != power > 0)
            level.SetBlock(pos, state.SetValue(Powered, power > 0), UpdateClients, false);
        (level.GetBlockEntity(pos) as StockLinkBlockEntity)?.SetPower(power);
    }

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam)
    {
        base.TriggerEvent(state, level, pos, eventId, eventParam);
        return level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) == true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as StockLinkBlockEntity)?.Dismantle();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes.Get(OutwardOf(state));

    protected override bool Holds(Level level, BlockPos pos, Direction side) => true;
}
