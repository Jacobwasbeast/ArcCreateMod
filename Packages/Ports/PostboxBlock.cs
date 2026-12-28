using System;
using ArcCreate.Decoration;
using ArcCreate.Logistics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Packages.Ports;

public sealed class PostboxBlock : PortBlock
{
    private static readonly SidedBoxes s_sides = new((2.0, 0.0, 0.0, 14.0, 14.0, 16.0));

    private static readonly BoxSet[] s_boxes = Array.ConvertAll(new[] { 0, 1, 2, 3 },
        side => new BoxSet(s_sides.Get(Direction.From2DDataValue(side))));

    public PostboxBlock() : base(Material.Wood, Facing, Open)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Open, false));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    private static AbstractProperty<bool> Open { get; } = (AbstractProperty<bool>)BooleanProperty.Create("open");

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal static bool IsOpen(BlockState state) => state.GetValue(Open);

    internal static BlockState SetOpen(BlockState state, bool isOpen) => state.SetValue(Open, isOpen);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreatePorts.PostboxType.Instantiate();

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return face.Axis == DirectionAxis.Y &&
               level.SetBlock(pos, state.SetValue(Facing, FacingOf(state).GetClockWise()), UpdateAll, false);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes[FacingOf(state).Data2D];
}
