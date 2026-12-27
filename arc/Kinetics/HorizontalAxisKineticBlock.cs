using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Portals;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public abstract class HorizontalAxisKineticBlock : KineticBlock
{
    protected HorizontalAxisKineticBlock(Material material) : base(material)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.X));
    }

    protected static EnumProperty<DirectionAxis> Axis => PortalBlock.Axis;

    public override DirectionAxis GetRotationAxis(BlockState state) => state.GetValue(Axis);

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos, false) ?? placer.GetDirection().GetClockWise();
        return DefaultBlockState.SetValue(Axis, shaft.Axis);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Axis, rotation.Rotate(AxisMath.Positive(state.GetValue(Axis))).Axis);
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        return around == DirectionAxis.Y
            ? state.SetValue(Axis, AxisMath.Across(state.GetValue(Axis), state.GetValue(Axis) == DirectionAxis.Z))
            : state;
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Axis, data == 0 ? DirectionAxis.X : DirectionAxis.Z);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state)
    {
        return state.GetValue(Axis) == DirectionAxis.X ? 0 : 1;
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis }, 1);
    }
}
