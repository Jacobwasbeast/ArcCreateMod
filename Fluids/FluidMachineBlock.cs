using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids;

public abstract class FluidMachineBlock : BaseEntityBlock, IWrenchable
{
    private readonly AABB _shape;

    protected FluidMachineBlock(AABB shape) : base(Material.Metal)
    {
        _shape = shape;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any());
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => _shape;

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is IFluidMachine machine ? machine.Cell.Signal : 0;
    }
}
