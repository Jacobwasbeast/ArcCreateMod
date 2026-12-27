using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration;

public abstract class DirectionalBlock : BoxedBlock, IWrenchable
{
    protected DirectionalBlock(Material material) : base(material, Facing)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP));
    }

    private static DirectionProperty Facing { get; } = new("facing", new HashSet<Direction>(Direction.Values));

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal BlockState Face(Direction facing) => DefaultBlockState.SetValue(Facing, facing);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Face(Direction.FromVec3(placer.GetViewVector(1.0f)));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        Direction facing = FacingOf(state);
        return facing.Axis != face.Axis &&
               level.SetBlock(pos, state.SetValue(Facing, AxisMath.Turn(facing, face.Axis)), UpdateAll, false);
    }
}
