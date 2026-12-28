using System.Collections.Generic;
using ArcCreate.Belts;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Funnels;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Logistics.Tunnels;

public class TunnelBlock : BaseEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    private readonly BeltCasing _casing;

    internal TunnelBlock(BeltCasing casing) : base(Material.Stone)
    {
        _casing = casing;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Axis, DirectionAxis.X)
            .SetValue(Shape, TunnelShape.Straight));
    }

    private static EnumProperty<DirectionAxis> Axis { get; } = new("axis", typeof(DirectionAxis),
        new HashSet<DirectionAxis> { DirectionAxis.X, DirectionAxis.Z });

    private static EnumProperty<TunnelShape> Shape { get; } = new("shape", typeof(TunnelShape), TunnelShape.All);

    internal static bool IsTunnel(BlockState state) => state.GetBlock() is TunnelBlock;

    internal static DirectionAxis AxisOf(BlockState state) => state.GetValue(Axis);

    internal static TunnelShape ShapeOf(BlockState state) => state.GetValue(Shape);

    internal static bool IsOpen(BlockState state, Direction side)
    {
        if (side.Axis == AxisOf(state))
            return true;
        TunnelShape shape = ShapeOf(state);
        return side == LeftOf(AxisOf(state)) ? shape.OpensLeft : side.Axis != DirectionAxis.Y && shape.OpensRight;
    }

    internal static bool IsJoined(LevelSource level, BlockPos pos, Direction side)
    {
        BlockState beside = level.GetBlockState(pos.Relative(side));
        return IsTunnel(beside) || IsFunnelInto(beside, side);
    }

    internal static void Settle(Level level, BlockPos pos)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is not TunnelBlock tunnel)
            return;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (!level.HasChunkAt(pos.Relative(side)))
                return;
        BlockState settled = tunnel.FindState(level, pos);
        if (ShapeOf(settled).IsBetween && ShapeOf(state).IsBetween)
            settled = settled.SetValue(Shape, ShapeOf(state));
        if (settled != state)
            level.SetBlock(pos, settled, UpdateAll, false);
        (level.GetBlockEntity(pos) as TunnelBlockEntity)?.FindSides();
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.TunnelType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => TunnelBoxes.Outline;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        int open = 0;
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (IsOpen(state, side))
                open |= 1 << side.Data2D;
        foreach (AABB box in TunnelBoxes.Get(open))
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override bool MayPlace(Level level, BlockPos pos)
    {
        BlockState below = level.GetBlockState(pos.Below());
        return base.MayPlace(level, pos) && BeltBlock.IsBelt(below) &&
               BeltBlock.SlopeOf(below) == BeltSlope.Horizontal;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int data, LivingEntity placer) => FindState(level, pos);

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        BlockState belt = level.GetBlockState(pos.Below());
        if (!level.IsClientSide && BeltBlock.IsBelt(belt) && BeltBlock.CasingOf(belt) == BeltCasing.None)
            BeltBlock.Encase(level, pos.Below(), _casing);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (level.IsClientSide)
            return;
        BlockState below = level.GetBlockState(pos.Below());
        if (fromPos == pos.Below() && (!BeltBlock.IsBelt(below) ||
                                       BeltBlock.SlopeOf(below) != BeltSlope.Horizontal ||
                                       BeltBlock.CasingOf(below) == BeltCasing.None))
            level.DestroyBlock(pos, true);
        else
            Settle(level, pos);
    }

    public virtual IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos.Below()) as BeltBlockEntity)?.Container;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return ShapeOf(state).IsBetween && level.SetBlock(pos, state.SetValue(Shape,
            ShapeOf(state) == TunnelShape.Window ? TunnelShape.Closed : TunnelShape.Window), UpdateClients, false);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Axis, rotation.Rotate(AxisMath.Positive(AxisOf(state))).Axis);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, Shape }, 2);
    }

    internal static Direction LeftOf(DirectionAxis axis) => AxisMath.Positive(axis).GetClockWise();

    private static bool IsFunnelInto(BlockState state, Direction movement)
    {
        return state.GetBlock() is BeltFunnelBlock funnel && BeltFunnelBlock.ShapeOf(state) == FunnelShape.Extended &&
               funnel.FacingOf(state) == movement.GetOpposite();
    }

    private static bool HasOutput(Level level, BlockPos belt, Direction side)
    {
        BlockState beside = level.GetBlockState(belt.Relative(side));
        return BeltBlock.IsBelt(beside)
            ? BeltBlock.FacingOf(beside).Axis == side.Axis
            : level.GetBlockEntity(belt.Relative(side)) is IBeltTarget target && target.AcceptsFrom(side);
    }

    private BlockState FindState(Level level, BlockPos pos)
    {
        BlockState below = level.GetBlockState(pos.Below());
        DirectionAxis axis = BeltBlock.IsBelt(below) ? BeltBlock.FacingOf(below).Axis : DirectionAxis.X;
        Direction left = LeftOf(axis);
        TunnelShape shape = TunnelShape.Find(HasOutput(level, pos.Below(), left),
            HasOutput(level, pos.Below(), left.GetOpposite()));
        if (shape == TunnelShape.Straight && IsBetween(level, pos, AxisMath.Positive(axis)))
            shape = TunnelShape.Window;
        return DefaultBlockState.SetValue(Axis, axis).SetValue(Shape, shape);
    }

    private static bool IsBetween(Level level, BlockPos pos, Direction along)
    {
        Direction back = along.GetOpposite();
        return IsJoined(level, pos, along) && IsJoined(level, pos, back) &&
               (IsTunnel(level.GetBlockState(pos.Relative(along))) ||
                IsTunnel(level.GetBlockState(pos.Relative(back))));
    }
}
