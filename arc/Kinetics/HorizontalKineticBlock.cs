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
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.North));
    }

    internal static DirectionProperty FacingProperty => HorizontalDirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(FacingProperty);

    public override DirectionAxis GetRotationAxis(BlockState state) => FacingOf(state).Axis;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == FacingOf(state).Axis;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos, false);
        return DefaultBlockState.SetValue(FacingProperty, shaft ?? placer.GetDirection().GetOpposite());
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(FacingProperty, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(FacingProperty, mirror.Apply(FacingOf(state)));
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        return around == DirectionAxis.Y ? state.SetValue(FacingProperty, FacingOf(state).GetClockWise()) : state;
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(FacingProperty, Direction.From2DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => FacingOf(state).Data2D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { FacingProperty }, 1);
    }
}
