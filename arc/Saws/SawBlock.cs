using ArcCreate.Breaking;
using ArcCreate.Kinetics;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Saws;

public sealed class SawBlock : SidewaysKineticBlock, IWorldlyContainerHolder, IPassingItems
{
    private const double Depth = 12.0;
    private static readonly FacingBoxes s_boxes = new(Depth);

    public SawBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(AlongFirst, false)
            .SetValue(Flipped, false));
    }

    internal static BooleanProperty Flipped { get; } = new("flipped");

    internal static bool IsAlongFirst(BlockState state) => state.GetValue(AlongFirst);

    internal static bool IsHorizontal(BlockState state) => FacingOf(state).Axis != DirectionAxis.Y;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMachines.SawType.Instantiate();

    public override DirectionAxis GetRotationAxis(BlockState state)
    {
        return IsHorizontal(state) ? FacingOf(state).Axis : base.GetRotationAxis(state);
    }

    public override bool HasShaftTowards(BlockState state, Direction face)
    {
        return IsHorizontal(state) ? face == FacingOf(state).GetOpposite() : base.HasShaftTowards(state, face);
    }

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_boxes.Get(FacingOf(state));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        return state.SetValue(Flipped,
            !IsHorizontal(state) && placer.GetDirection().AxisDirection == AxisDirection.Positive);
    }

    public override BlockState GetTurned(BlockState state, DirectionAxis around)
    {
        BlockState turned = base.GetTurned(state, around);
        return !IsHorizontal(turned) && around == DirectionAxis.Y && !IsAlongFirst(state) ? Flip(turned) : turned;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        BlockState turned = base.Rotate(state, rotation);
        if (IsHorizontal(state) || rotation == Rotation.None)
            return turned;
        return rotation == Rotation.Clockwise180 || rotation == Rotation.Clockwise90 != IsAlongFirst(state)
            ? Flip(turned)
            : turned;
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        BlockState mirrored = base.Mirror(state, mirror);
        return !IsHorizontal(state) &&
               mirror == (IsAlongFirst(state) ? ConsolesForever.Core.Mirror.FrontBack
                   : ConsolesForever.Core.Mirror.LeftRight)
            ? Flip(mirrored)
            : mirrored;
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        ContactDamage.Hurt(level, pos, entity, MachineDamage.Saw);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        if (!level.IsClientSide && entity is ItemEntity dropped &&
            level.GetBlockEntity(new BlockPos(entity)) is SawBlockEntity saw)
            saw.Catch(dropped);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return FacingOf(state) == Direction.UP && player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (FilterClick.Use(level, pos, player, hand, SawFilterSlots.Find(state, direction), hitX, hitY, hitZ))
            return true;
        if (FacingOf(state) != Direction.UP || !player.GetItemInHand(hand).IsEmpty())
            return false;
        if (!level.IsClientSide && level.GetBlockEntity(pos) is SawBlockEntity saw)
            saw.Table.GiveItems(player);
        return true;
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as SawBlockEntity)?.Table.Inventory;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is SawBlockEntity saw)
            Containers.DropContents(level, pos, saw.Table.Inventory);
        base.OnRemove(level, pos, state);
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing, AlongFirst, Flipped }, 3);
    }

    private static BlockState Flip(BlockState state) => state.SetValue(Flipped, !state.GetValue(Flipped));
}
