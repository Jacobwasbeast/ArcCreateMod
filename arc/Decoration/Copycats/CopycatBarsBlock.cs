using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Decoration.Copycats;

public sealed class CopycatBarsBlock : PropertyBlock, IWrenchable
{
    public CopycatBarsBlock() : base(Material.Metal, Facing)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP));
    }

    private static DirectionProperty Facing { get; } = new("facing", new HashSet<Direction>(Direction.Values));

    internal BlockState GetBars(Direction facing) => DefaultBlockState.SetValue(Facing, facing);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return GetBars(Direction.FromVec3(placer.GetViewVector(1.0f)));
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Items.Air;

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return GetBars(rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(state.GetValue(Facing)));
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        Direction facing = state.GetValue(Facing);
        return facing.Axis != face.Axis &&
               level.SetBlock(pos, GetBars(AxisMath.Turn(facing, face.Axis)), UpdateAll, false);
    }
}
