using System.Collections.Generic;
using ArcCreate.Logistics.Filters;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Funnels;

public abstract class BaseFunnelBlock : BaseEntityBlock, IWrenchable
{
    protected BaseFunnelBlock(bool hasFilter) : base(Material.Stone)
    {
        HasFilter = hasFilter;
        StoresAllStates = true;
    }

    internal bool HasFilter { get; }

    internal static BooleanProperty Powered { get; } = new("powered");

    internal static Direction FindFacing(BlockState state) => (state.GetBlock() as BaseFunnelBlock)?.FacingOf(state);

    internal abstract Direction FacingOf(BlockState state);

    internal abstract FunnelMode GetMode(Level level, BlockPos pos, BlockState state);

    internal abstract bool Collects(BlockState state);

    internal abstract float GetFlapOffset(BlockState state);

    protected abstract AABB[] GetBoxes(BlockState state, bool isForItems);

    protected abstract BlockState Settle(Level level, BlockPos pos, BlockState state);

    public abstract bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.FunnelType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Undefined;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        foreach (AABB box in GetBoxes(state, entity is ItemEntity))
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (level.IsClientSide)
            return;
        bool isPowered = level.HasNeighborSignal(pos);
        BlockState settled = Settle(level, pos, state).SetValue(Powered, isPowered);
        if (settled == state)
            return;
        ItemInstance filter = (level.GetBlockEntity(pos) as FunnelBlockEntity)?.Filter.Item;
        level.SetBlock(pos, settled, UpdateAll, false);
        if (settled.GetBlock() != this && filter is { } kept && !kept.IsEmpty())
            (level.GetBlockEntity(pos) as FunnelBlockEntity)?.SetFilter(kept);
        if (isPowered != state.GetValue(Powered))
            (level.GetBlockEntity(pos) as FunnelBlockEntity)?.Hurry();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return HasFilter && player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return HasFilter && FilterClick.Use(level, pos, player, hand, FunnelFilterSlots.Find(state, direction), hitX,
            hitY, hitZ);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;
}
