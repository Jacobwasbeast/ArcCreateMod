using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Depots;

public sealed class DepotBlock : BaseEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    private static readonly AABB s_shape = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 13.0 / 16.0, 1.0);

    public DepotBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any());
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.DepotType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction)
    {
        return direction == Direction.Down ? BlockFaceShape.Solid : BlockFaceShape.Undefined;
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return DepotHands.FindContainer(level, pos);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return DepotHands.CanUse(level, pos, player);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return DepotHands.Use(level, pos, player, hand, direction);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        DepotHands.Catch(level, entity);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        DepotHands.DropItems(level, pos);
        base.OnRemove(level, pos, state);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return DepotHands.GetSignal(level, pos);
    }
}
