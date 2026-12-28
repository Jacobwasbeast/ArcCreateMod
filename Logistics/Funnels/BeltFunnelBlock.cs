using System.Collections.Generic;
using ArcCreate.Advancements;
using ArcCreate.Belts;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Logistics.Funnels;

public sealed class BeltFunnelBlock : BaseFunnelBlock
{
    private const float ExtendedOffset = 8.0f / 16.0f;
    private const float AcrossOffset = -2.0f / 16.0f;

    private readonly FunnelBlock _wallForm;

    internal BeltFunnelBlock(FunnelBlock wallForm) : base(wallForm.HasFilter)
    {
        _wallForm = wallForm;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North)
            .SetValue(Shape, FunnelShape.Retracted).SetValue(Powered, false));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    private static EnumProperty<FunnelShape> Shape { get; } = new("shape", typeof(FunnelShape),
        new HashSet<FunnelShape>
        {
            FunnelShape.Retracted, FunnelShape.Extended, FunnelShape.Pushing, FunnelShape.Pulling
        });

    internal static FunnelShape ShapeOf(BlockState state) => state.GetValue(Shape);

    internal static bool HasSupport(Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos.Below()) is IBeltTarget { CarriesFunnels: true };
    }

    internal override Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal override FunnelMode GetMode(Level level, BlockPos pos, BlockState state)
    {
        if (state.GetValue(Powered))
            return FunnelMode.Paused;
        FunnelShape shape = ShapeOf(state);
        if (shape == FunnelShape.Pulling)
            return FunnelMode.TakeFromBelt;
        if (shape == FunnelShape.Pushing)
            return FunnelMode.PushToBelt;
        if (level.GetBlockEntity(pos.Below()) is not BeltBlockEntity belt)
            return FunnelMode.Paused;
        return belt.MovementFacing == FacingOf(state) ? FunnelMode.PushToBelt : FunnelMode.TakeFromBelt;
    }

    internal override bool CountsItems(Level level, BlockPos pos, BlockState state)
    {
        return ShapeOf(state) == FunnelShape.Pushing || level.GetBlockState(pos.Below()).GetBlock() is BeltBlock;
    }

    internal override bool Collects(BlockState state) => ShapeOf(state) != FunnelShape.Pushing;

    internal override float GetFlapOffset(BlockState state)
    {
        FunnelShape shape = ShapeOf(state);
        return shape == FunnelShape.Extended ? ExtendedOffset : shape == FunnelShape.Retracted ? 0.0f : AcrossOffset;
    }

    internal BlockState GetPlaced(Level level, BlockPos pos, Direction facing, bool extracting)
    {
        return DefaultBlockState.SetValue(Facing, facing)
            .SetValue(Shape, FindShape(level.GetBlockState(pos.Below()), facing, extracting));
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return FunnelShapes.GetOutline(FacingOf(state), ShapeOf(state));
    }

    protected override AABB[] GetBoxes(BlockState state, bool isForItems)
    {
        FunnelShape shape = ShapeOf(state);
        return isForItems && (shape == FunnelShape.Pulling || shape == FunnelShape.Pushing)
            ? FunnelShapes.GetBack(FacingOf(state))
            : FunnelShapes.GetBoxes(FacingOf(state), shape);
    }

    protected override BlockState Settle(Level level, BlockPos pos, BlockState state)
    {
        FunnelShape shape = ShapeOf(state);
        if (!HasSupport(level, pos))
            return _wallForm.GetPlaced(FacingOf(state), shape == FunnelShape.Pushing);
        FunnelShape found = FindShape(level.GetBlockState(pos.Below()), FacingOf(state), shape != FunnelShape.Pulling);
        return found == FunnelShape.Retracted && shape == FunnelShape.Extended ? state : state.SetValue(Shape, found);
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        FunnelShape shape = ShapeOf(state);
        FunnelShape turned = shape == FunnelShape.Pulling ? FunnelShape.Pushing :
            shape == FunnelShape.Pushing ? FunnelShape.Pulling :
            shape == FunnelShape.Extended || !IsLevel(level.GetBlockState(pos.Below())) ? FunnelShape.Retracted :
            FunnelShape.Extended;
        if (turned == shape || !level.SetBlock(pos, state.SetValue(Shape, turned), UpdateAll, false))
            return false;
        BlockState opposite = level.GetBlockState(pos.Relative(FacingOf(state)));
        if (turned == FunnelShape.Extended && opposite.GetBlock() is BeltFunnelBlock &&
            ShapeOf(opposite) == FunnelShape.Extended && FacingOf(opposite) == FacingOf(state).GetOpposite())
            AndesiteAdvancements.FunnelKiss.AwardTo(player);
        return true;
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(_wallForm);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(Item.ByBlock(_wallForm));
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
        return new BlockStateDefinition(this, new Property[] { Facing, Shape, Powered }, 3);
    }

    private static bool IsLevel(BlockState below)
    {
        return below.GetBlock() is not BeltBlock || BeltBlock.SlopeOf(below) == BeltSlope.Horizontal;
    }

    private static FunnelShape FindShape(BlockState below, Direction facing, bool extracting)
    {
        if (below.GetBlock() is BeltBlock && BeltBlock.FacingOf(below).Axis == facing.Axis)
            return FunnelShape.Retracted;
        return extracting ? FunnelShape.Pushing : FunnelShape.Pulling;
    }
}
