using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util.Math;

namespace ArcCreate.Fluids.Pipes;

public abstract class BasePipeBlock : BaseEntityBlock, IPipeBlock, IWrenchable
{
    protected BasePipeBlock() : base(Material.Metal)
    {
    }

    public abstract bool IsOpenAt(BlockState state, Direction side);

    public abstract bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        PipePropagator.Schedule(level, pos, this);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        PipePropagator.OnNeighborChanged(level, pos, state, fromPos);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        PipePropagator.Rebuild(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            PipePropagator.Rebuild(level, pos, state);
        base.OnRemove(level, pos, state);
    }
}
