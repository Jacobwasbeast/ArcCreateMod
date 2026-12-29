using System.Collections.Generic;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Metalwork;

public sealed class MetalScaffoldBlock : PropertyBlock, IWrenchable
{
    private const double Tolerance = 1.0e-5;

    private static readonly BoxSet s_hanging = new((0, 8, 0, 16, 16, 16));

    private static readonly BoxSet s_standing = new((0, 14, 0, 16, 16, 16), (0, 0, 0, 2, 16, 2),
        (14, 0, 0, 16, 16, 2), (0, 0, 14, 2, 16, 16), (14, 0, 14, 16, 16, 16));

    private static readonly BoxSet s_outline = new((0, 8, 0, 16, 16, 16), (0, 0, 0, 2, 16, 2), (0, 0, 14, 2, 16, 16),
        (14, 0, 0, 16, 16, 2), (14, 0, 14, 16, 16, 16));

    public MetalScaffoldBlock() : base(Material.Decoration, Hanging)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Hanging, false));
        SetClimbable();
    }

    public override bool ActsAsScaffolding => true;

    private static AbstractProperty<bool> Hanging { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("bottom");

    internal static bool IsHanging(BlockState state) => state.GetValue(Hanging);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return IsHanging(state) ? s_hanging.Outline : FullBlockShape;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (IsHanging(state))
            s_hanging.AddCollisions(this, pos, entityBox, collidingBoxes);
        else if (entity == null || entity.Y > pos.Y + 1.0 - Tolerance && !entity.IsSneaking())
            s_standing.AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        (IsHanging(state) ? s_hanging : s_outline).AddOutlines(pos, boxes);
    }

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool CanContainLiquid(BlockState state) => true;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        BlockState beside = levelSource.GetBlockState(pos.Relative(direction));
        if (direction.Axis != DirectionAxis.Y && beside.GetBlock() is MetalScaffoldBlock)
            return !IsHanging(state) && IsHanging(beside);
        return !beside.IsSolidRender();
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return Settle(level, pos, DefaultBlockState);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        BlockState settled = Settle(level, pos, state);
        if (!level.IsClientSide && settled != state)
            level.SetBlock(pos, settled, UpdateAll, false);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    private BlockState Settle(Level level, BlockPos pos, BlockState state)
    {
        BlockPos below = pos.Below();
        BlockState ground = level.GetBlockState(below);
        return state.SetValue(Hanging, ground.GetBlock() != this &&
                                       ground.GetBlockFaceShape(level, below, Direction.UP) != BlockFaceShape.Solid);
    }
}
