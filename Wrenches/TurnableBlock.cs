using ArcCreate.Kinetics;
using ArcCreate.Shapes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Wrenches;

public abstract class TurnableBlock : Block, IWrenchable
{
    protected TurnableBlock(Material material) : base(material)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP));
    }

    internal static DirectionProperty Facing => DirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction look = Direction.FromVec3(placer.GetViewVector(1.0f));
        return DefaultBlockState.SetValue(Facing, placer.IsSneaking() ? look : look.GetOpposite());
    }

    public virtual bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockState turned = state.SetValue(Facing, AxisMath.Turn(FacingOf(state), face.Axis));
        return turned != state && level.SetBlockAndUpdate(pos, turned);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(FacingOf(state)));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Facing, Direction.From3DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => FacingOf(state).Data3D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing }, 1);
    }
}
