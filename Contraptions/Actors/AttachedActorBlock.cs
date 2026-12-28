using ArcCreate.Decoration;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Actors;

public abstract class AttachedActorBlock : BoxedBlock, IWrenchable
{
    private static readonly DirectionalBoxes s_boxes = new((0.0, 0.0, 2.0, 16.0, 3.0, 14.0));

    protected AttachedActorBlock() : base(Material.Stone, FacingProperty)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.North));
    }

    private static DirectionProperty FacingProperty => HorizontalDirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(FacingProperty);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        if (direction.Axis == DirectionAxis.Y)
            return Face(placer.GetDirection().GetOpposite());
        BlockState clicked = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        return Face(clicked.GetBlock() is AttachedActorBlock ? FacingOf(clicked) : direction);
    }

    protected BlockState Face(Direction facing) => DefaultBlockState.SetValue(FacingProperty, facing);

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = FacingOf(state);
        BlockPos behind = pos.Relative(facing.GetOpposite());
        return level.GetBlockState(behind).GetBlockFaceShape(level, behind, facing) == BlockFaceShape.Solid;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState Rotate(BlockState state, Rotation rotation) => Face(rotation.Rotate(FacingOf(state)));

    public override BlockState Mirror(BlockState state, Mirror mirror) => Face(mirror.Apply(FacingOf(state)));

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes.Get(FacingOf(state));
}
