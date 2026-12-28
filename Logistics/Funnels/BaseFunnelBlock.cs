using System.Collections.Generic;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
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

    internal abstract bool CountsItems(Level level, BlockPos pos, BlockState state);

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
        Direction direction) => FaceSupport.Find(state, direction);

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
        var before = level.GetBlockEntity(pos) as FunnelBlockEntity;
        if (settled.GetBlock() != this)
            level.RemoveBlockEntity(pos);
        level.SetBlock(pos, settled, UpdateAll, false);
        if (settled.GetBlock() != this && before != null)
            (level.GetBlockEntity(pos) as FunnelBlockEntity)?.TakeSettings(before);
        if (isPowered != state.GetValue(Powered))
            (level.GetBlockEntity(pos) as FunnelBlockEntity)?.Hurry();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        (level.GetBlockEntity(pos) as FunnelBlockEntity)?.Filter.Drop(level, pos);
        base.OnRemove(level, pos, state);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;
}
