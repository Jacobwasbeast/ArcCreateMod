using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Cardboard;

public class CardboardBlock : PropertyBlock
{
    public CardboardBlock() : base(Material.Wood, Axis)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.X));
    }

    private static EnumProperty<DirectionAxis> Axis { get; } = new("axis", typeof(DirectionAxis),
        new HashSet<DirectionAxis> { DirectionAxis.X, DirectionAxis.Z });

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return placer == null ? DefaultBlockState : DefaultBlockState.SetValue(Axis, placer.GetDirection().Axis);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Axis, rotation.Rotate(AxisMath.Positive(state.GetValue(Axis))).Axis);
    }
}
