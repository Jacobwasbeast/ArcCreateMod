using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Metalwork;

public sealed class BracketBlock : PropertyBlock, IWrenchable
{
    public BracketBlock() : base(Material.Decoration, Facing, AlongFirst, Kind)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(AlongFirst, false)
            .SetValue(Kind, BracketKind.Pipe));
    }

    private static DirectionProperty Facing { get; } = new("facing", new HashSet<Direction>(Direction.Values));

    private static AbstractProperty<bool> AlongFirst { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("axis_along_first");

    private static EnumProperty<BracketKind> Kind { get; } = new("type", typeof(BracketKind),
        new HashSet<BracketKind> { BracketKind.Pipe, BracketKind.Cog, BracketKind.Shaft });

    internal BlockState FindState(IBracketHolder holder, Direction side)
    {
        DirectionAxis held = holder.BracketAxis;
        if (held == null || held == side.Axis)
            return null;
        bool isAlongFirst = held != (side.Axis == DirectionAxis.Z ? DirectionAxis.Y : DirectionAxis.Z);
        return DefaultBlockState.SetValue(Kind, holder.BracketKind).SetValue(Facing, side)
            .SetValue(AlongFirst, isAlongFirst);
    }

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        bool isQuarterTurn = rotation.Rotate(Direction.North).Axis == DirectionAxis.X;
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)))
            .SetValue(AlongFirst, state.GetValue(AlongFirst) != isQuarterTurn);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        Direction turned = AxisMath.Turn(state.GetValue(Facing), face.Axis);
        return turned != state.GetValue(Facing) &&
               level.SetBlock(pos, state.SetValue(Facing, turned), UpdateAll, false);
    }
}
