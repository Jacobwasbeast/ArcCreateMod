using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Fluids.Pipes;

public sealed class SmartPipeBlock : BasePipeBlock
{
    private static readonly SidedBoxes s_floor = new((4, 4, 0, 12, 12, 16), (3, 3, 3, 13, 13, 13),
        (5, 13, 5, 11, 14, 13), (5, 14, 6, 11, 15, 12), (5, 15, 7, 11, 16, 11), (5, 16, 8, 11, 17, 10));

    private static readonly SidedBoxes s_wall = new((4, 0, 4, 12, 16, 12), (3, 3, 3, 13, 13, 13),
        (5, 5, 2, 11, 13, 3), (5, 6, 1, 11, 12, 2), (5, 7, 0, 11, 11, 1), (5, 8, -1, 11, 10, 0));

    private static readonly SidedBoxes s_ceiling = new((4, 4, 0, 12, 12, 16), (3, 3, 3, 13, 13, 13),
        (5, 2, 5, 11, 3, 13), (5, 1, 6, 11, 2, 12), (5, 0, 7, 11, 1, 11), (5, -1, 8, 11, 0, 10));

    public SmartPipeBlock()
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(GrindstoneBlock.Face, GrindstoneBlock.Wall)
            .SetValue(Facing, Direction.North));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static AttachFace FaceOf(BlockState state) => state.GetValue(GrindstoneBlock.Face);

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public override bool IsOpenAt(BlockState state, Direction side)
    {
        return side.Axis == (FaceOf(state) == GrindstoneBlock.Wall ? DirectionAxis.Y : FacingOf(state).Axis);
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreatePipes.SmartType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return BoxesOf(state).GetOutline(FacingOf(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        foreach (AABB box in BoxesOf(state).Get(FacingOf(state)))
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction[] looks = PlacementAssist.SortByLook(placer, direction);
        Direction first = looks[0];
        BlockState placed = first.Axis == DirectionAxis.Y
            ? Place(first == Direction.UP ? GrindstoneBlock.Ceiling : GrindstoneBlock.Floor, placer.GetDirection())
            : Place(GrindstoneBlock.Wall, first.GetOpposite());
        DirectionAxis along = FindNeighbourAxis(level, pos);
        if (along == DirectionAxis.Y)
            return Place(GrindstoneBlock.Wall, FacingOf(placed).GetOpposite());
        if (along == null)
            return placed;
        if (FaceOf(placed) == GrindstoneBlock.Wall)
            placed = placed.SetValue(GrindstoneBlock.Face, GrindstoneBlock.Floor);
        foreach (Direction look in looks)
            if (look.Axis == along)
                placed = placed.SetValue(Facing, look.GetOpposite());
        return placed;
    }

    private static DirectionAxis FindNeighbourAxis(Level level, BlockPos pos)
    {
        DirectionAxis along = null;
        foreach (Direction side in Direction.Values)
        {
            if (!PipeSearch.CanConnect(level, pos.Relative(side), side))
                continue;
            if (along != null && along != side.Axis)
                return null;
            along = side.Axis;
        }

        return along;
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != DirectionAxis.Y)
            return false;
        level.SetBlockAndUpdate(pos, state.SetValue(Facing, FacingOf(state).GetClockWise()));
        PipePropagator.Schedule(level, pos, this);
        return true;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return FilterClick.Use(level, pos, player, hand, SmartPipeSlot.Find(state), hitX, hitY, hitZ);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { GrindstoneBlock.Face, Facing }, 2);
    }

    private static SidedBoxes BoxesOf(BlockState state)
    {
        AttachFace face = FaceOf(state);
        if (face == GrindstoneBlock.Wall)
            return s_wall;
        return face == GrindstoneBlock.Ceiling ? s_ceiling : s_floor;
    }

    private BlockState Place(AttachFace face, Direction facing)
    {
        return DefaultBlockState.SetValue(GrindstoneBlock.Face, face).SetValue(Facing, facing);
    }
}
