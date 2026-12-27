using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Logistics.Funnels;

public sealed class FunnelBlock : BaseFunnelBlock
{
    private const float FlapOffset = -1.0f / 16.0f;

    public FunnelBlock(bool hasFilter = false) : base(hasFilter)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Extracting, false)
            .SetValue(Powered, false));
        BeltForm = new BeltFunnelBlock(this);
    }

    internal BeltFunnelBlock BeltForm { get; }

    private static DirectionProperty Facing => DirectionalBlock.Facing;
    private static BooleanProperty Extracting { get; } = new("extracting");

    internal override Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal override FunnelMode GetMode(Level level, BlockPos pos, BlockState state)
    {
        return state.GetValue(Powered) ? FunnelMode.Paused :
            state.GetValue(Extracting) ? FunnelMode.Extract : FunnelMode.Collect;
    }

    internal override bool Collects(BlockState state) => !state.GetValue(Extracting);

    internal override float GetFlapOffset(BlockState state) => FlapOffset;

    internal BlockState GetPlaced(Direction facing, bool extracting)
    {
        return DefaultBlockState.SetValue(Facing, facing).SetValue(Extracting, extracting);
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return FunnelShapes.GetOutline(FacingOf(state));
    }

    protected override AABB[] GetBoxes(BlockState state, bool isForItems)
    {
        Direction facing = FacingOf(state);
        return isForItems && facing.Axis != DirectionAxis.Y
            ? FunnelShapes.GetBack(facing)
            : FunnelShapes.GetBoxes(facing);
    }

    protected override BlockState Settle(Level level, BlockPos pos, BlockState state)
    {
        return FacingOf(state).Axis != DirectionAxis.Y && BeltFunnelBlock.HasSupport(level, pos)
            ? BeltForm.GetPlaced(level, pos, FacingOf(state), state.GetValue(Extracting))
            : state;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = GetPlaced(FindRoom(level, pos, direction, placer), !placer.IsSneaking());
        return Settle(level, pos, state).SetValue(Powered, level.HasNeighborSignal(pos));
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return level.SetBlock(pos, state.SetValue(Extracting, !state.GetValue(Extracting)), UpdateAll, false);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return base.TestUse(level, pos, state, player) ||
               GetMode(level, pos, state) == FunnelMode.Collect && CanPutIn(player.GetMainHandItem());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (base.Use(level, pos, state, player, hand, direction, hitX, hitY, hitZ, clientSide))
            return true;
        ItemInstance held = player.GetItemInHand(hand);
        if (direction != FacingOf(state) || !CanPutIn(held) || GetMode(level, pos, state) != FunnelMode.Collect)
            return false;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not FunnelBlockEntity funnel)
            return true;
        funnel.Insert(held);
        return true;
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!level.IsClientSide && entity is ItemEntity { Removed: false } dropped &&
            GetMode(level, pos, state) == FunnelMode.Collect)
            (level.GetBlockEntity(pos) as FunnelBlockEntity)?.Collect(dropped, FacingOf(state));
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(FacingOf(state)));
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, Extracting, Powered }, 3);
    }

    private static bool CanPutIn(ItemInstance held) => !held.IsEmpty() && held.GetItem() is not WrenchItem;

    private static Direction FindRoom(Level level, BlockPos pos, Direction clicked, LivingEntity placer)
    {
        Direction seen = Direction.FromVec3(placer.GetViewVector(1.0f)).GetOpposite();
        if (HasRoom(level, pos, clicked))
            return clicked;
        if (HasRoom(level, pos, seen))
            return seen;
        foreach (Direction facing in Direction.Values)
            if (HasRoom(level, pos, facing))
                return facing;
        return clicked;
    }

    private static bool HasRoom(Level level, BlockPos pos, Direction facing)
    {
        return FindFacing(level.GetBlockState(pos.Relative(facing.GetOpposite()))) == null;
    }
}
