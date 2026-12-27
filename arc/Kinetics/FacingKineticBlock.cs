using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public abstract class FacingKineticBlock : KineticBlock
{
    protected FacingKineticBlock(Material material) : base(material)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP));
    }

    protected static DirectionProperty Facing => DirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public override DirectionAxis GetRotationAxis(BlockState state) => state.GetValue(Facing).Axis;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos);
        Direction look = Direction.FromVec3(placer.GetViewVector(1.0f));
        if (placer.IsSneaking())
            return DefaultBlockState.SetValue(Facing, look);
        return DefaultBlockState.SetValue(Facing, (shaft ?? look).GetOpposite());
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        return state.SetValue(Facing, AxisMath.Turn(FacingOf(state), around));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Facing, Direction.From3DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data3D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing }, 1);
    }
}
