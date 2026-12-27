using ArcCreate.Decoration;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Fans.Nozzles;

public sealed class NozzleBlock : BoxedBlock, IEntityBlock, IWrenchable
{
    private static readonly DirectionalBoxes s_boxes = new((2.0, 0.0, 2.0, 14.0, 13.0, 14.0),
        (1.0, 13.0, 1.0, 15.0, 15.0, 3.0), (1.0, 13.0, 13.0, 15.0, 15.0, 15.0), (1.0, 13.0, 3.0, 3.0, 15.0, 13.0),
        (13.0, 13.0, 3.0, 15.0, 15.0, 13.0));

    public NozzleBlock() : base(Material.Stone, FacingProperty)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(FacingProperty, Direction.UP));
        BlockEntity = true;
    }

    private static DirectionProperty FacingProperty => ConsolesForever.Blocks.DirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(FacingProperty);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateNozzles.NozzleType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) => Face(direction);

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        return base.MayPlace(level, pos, direction) && IsOnFan(level, pos, direction);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return IsOnFan(level, pos, FacingOf(state));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide && !CanSurvive(level, pos, state))
            level.DestroyBlock(pos, true);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState Rotate(BlockState state, Rotation rotation) => Face(rotation.Rotate(FacingOf(state)));

    public override BlockState Mirror(BlockState state, Mirror mirror) => Face(mirror.Apply(FacingOf(state)));

    protected override BoxSet GetBoxes(BlockState state) => s_boxes.Get(FacingOf(state));

    private static bool IsOnFan(Level level, BlockPos pos, Direction facing)
    {
        return level.GetBlockEntity(pos.Relative(facing.GetOpposite())) is FanBlockEntity fan && fan.Facing == facing;
    }

    private BlockState Face(Direction facing) => DefaultBlockState.SetValue(FacingProperty, facing);
}
