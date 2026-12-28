using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Kinetics;

public abstract class AxisKineticBlock : KineticBlock
{
    protected AxisKineticBlock(Material material) : base(material)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.Y));
    }

    protected static EnumProperty<DirectionAxis> Axis => RotatedPillarBlock.RotatedPillarBlockAxisProperty;

    public override DirectionAxis GetRotationAxis(BlockState state) => state.GetValue(Axis);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos);
        DirectionAxis axis;
        if (shaft == null)
            axis = Direction.FromVec3(placer.GetViewVector(1.0f)).Axis;
        else
            axis = placer.IsSneaking() ? direction.Axis : shaft.Axis;
        return DefaultBlockState.SetValue(Axis, axis);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        Direction turned = rotation.Rotate(AxisMath.Positive(state.GetValue(Axis)));
        return state.SetValue(Axis, turned.Axis);
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        return state.SetValue(Axis, AxisMath.Turn(AxisMath.Positive(state.GetValue(Axis)), around).Axis);
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Axis, DirectionAxis.Values[data % DirectionAxis.Values.Length]);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => (int)state.GetValue(Axis).Id;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis }, 1);
    }
}
