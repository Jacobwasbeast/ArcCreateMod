using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Crates;

public sealed class CreativeCrateBlock : TurnableBlock, IEntityBlock, IWorldlyContainerHolder
{
    private const double Edge = 1.0 / 16.0;

    private static readonly AABB s_shape = AABB.NewPermanent(Edge, 0.0, Edge, 1.0 - Edge, 1.0 - 2.0 * Edge, 1.0 - Edge);

    public CreativeCrateBlock() : base(Material.Stone)
    {
        BlockEntity = true;
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateLogistics.CreativeCrateType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as CreativeCrateBlockEntity)?.Container;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        (level.GetBlockEntity(pos) as CreativeCrateBlockEntity)?.Filter.Drop(level, pos);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }
}
