using ArcCreate.Advancements;
using ArcCreate.Belts;
using ArcCreate.Machines;
using ArcCreate.Packages;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Chutes;

public abstract class BaseChuteBlock : BaseEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    protected BaseChuteBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
    }

    internal virtual Direction FacingOf(BlockState state) => Direction.Down;

    internal virtual bool IsOpen(BlockState state) => true;

    internal virtual bool HasWindow(BlockState state) => false;

    internal static Direction FindFacing(BlockState state) => (state.GetBlock() as BaseChuteBlock)?.FacingOf(state);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as ChuteBlockEntity)?.Container;
    }

    public virtual bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) =>
        false;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().IsEmpty() && level.GetBlockEntity(pos) is ChuteBlockEntity chute &&
               !chute.Item.IsEmpty();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!player.GetItemInHand(hand).IsEmpty() || !player.Abilities.MayBuild ||
            level.GetBlockEntity(pos) is not ChuteBlockEntity chute || chute.Item.IsEmpty())
            return false;
        if (level.IsClientSide)
            return true;
        ItemInstance taken = chute.Item;
        chute.SetItem(ItemInstance.Empty);
        MachineItems.Give(player, level, taken);
        return true;
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        if (level.IsClientSide || LooseItems.Find(entity).IsEmpty() ||
            level.GetBlockEntity(new BlockPos(entity.X, entity.Y + 0.5, entity.Z).Below()) is not
                ChuteBlockEntity chute)
            return;
        LandedItems.Catch(chute, entity, Direction.Down, chute.Pos, 1.0);
        if (entity is PackageEntity { Removed: true } package)
            LogisticsAdvancements.PackageChuteThrow.AwardTo(package.ThrownBy);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (fromPos.Equals(pos.Below()))
            (level.GetBlockEntity(pos) as ChuteBlockEntity)?.Air.ScheduleRebuild();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        var chute = level.IsClientSide ? null : level.GetBlockEntity(pos) as ChuteBlockEntity;
        base.OnRemove(level, pos, state);
        chute?.Dismantle(state);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;
}
