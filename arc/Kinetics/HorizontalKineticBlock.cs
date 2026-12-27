using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public abstract class HorizontalKineticBlock : KineticBlock
{
    protected HorizontalKineticBlock(Material material) : base(material)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public override DirectionAxis GetRotationAxis(BlockState state) => FacingOf(state).Axis;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == FacingOf(state).Axis;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos, false);
        return DefaultBlockState.SetValue(Facing, shaft ?? placer.GetDirection().GetOpposite());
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
        return DefaultBlockState.SetValue(Facing, Direction.From2DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => FacingOf(state).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing }, 1);
    }
}
