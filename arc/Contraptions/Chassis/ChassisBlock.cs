using System;
using ArcCreate.Contraptions.Glue;
using ArcCreate.Decoration;
using ArcCreate.Kinetics;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Contraptions.Chassis;

public abstract class ChassisBlock : PropertyBlock, IEntityBlock, IWrenchable
{
    private const float SlimeVolume = 0.5f;

    protected ChassisBlock(params Property[] properties) : base(Material.Wood, properties)
    {
        BlockEntity = true;
        BlockState state = StateDefinition.Any().SetValue(AxisProperty, DirectionAxis.Y);
        foreach (Property property in properties)
            if (property is AbstractProperty<bool> side)
                state = state.SetValue(side, false);
        RegisterDefaultState(state);
    }

    protected static EnumProperty<DirectionAxis> AxisProperty => RotatedPillarBlock.RotatedPillarBlockAxisProperty;

    internal static DirectionAxis AxisOf(BlockState state) => state.GetValue(AxisProperty);

    internal static bool IsSticky(BlockState state, Direction side)
    {
        return state.GetBlock() is ChassisBlock block && block.FindSide(AxisOf(state), side) is { } property &&
               state.GetValue(property);
    }

    internal static bool CanBeSticky(BlockState state, Direction side)
    {
        return state.GetBlock() is ChassisBlock block && block.FindSide(AxisOf(state), side) != null;
    }

    public abstract BlockEntity NewBlockEntity(Level level, int data);

    protected abstract AbstractProperty<bool> FindSide(DirectionAxis axis, Direction side);

    protected virtual bool AcceptsSlime(Level level, BlockPos pos, BlockState state, Direction side) => true;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(AxisProperty, direction.Axis);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.MayBuild() && (IsSlime(player.GetMainHandItem()) ||
                                     player.IsSneaking() && player.GetMainHandItem().IsEmpty());
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!TestUse(level, pos, state, player) || FindSide(AxisOf(state), direction) is not { } side)
            return false;
        bool adds = IsSlime(player.GetItemInHand(hand));
        BlockState changed = adds && state.GetValue(side)
            ? CoverAll(level, pos, state)
            : AcceptsSlime(level, pos, state, direction)
                ? state.SetValue(side, adds)
                : state;
        if (changed == state)
            return adds;
        if (level.IsClientSide)
        {
            level.AddParticle(ParticleType.ParticleSlime, pos.X + hitX, pos.Y + hitY, pos.Z + hitZ, 0.0, 0.0, 0.0,
                Array.Empty<int>());
            return true;
        }

        GlueEffects.PlaySlime(level, pos, SlimeVolume, 1.0f);
        level.SetBlockAndUpdate(pos, changed);
        return true;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation) => Move(state, rotation.Rotate);

    public override BlockState Mirror(BlockState state, Mirror mirror) => Move(state, mirror.Apply);

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockState turned = state.SetValue(AxisProperty,
            AxisMath.Turn(AxisMath.Positive(AxisOf(state)), face.Axis).Axis);
        return turned != state && level.SetBlockAndUpdate(pos, turned);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    internal BlockState Move(BlockState state, Func<Direction, Direction> move)
    {
        DirectionAxis axis = AxisOf(state);
        DirectionAxis moved = move(AxisMath.Positive(axis)).Axis;
        BlockState result = DefaultBlockState.SetValue(AxisProperty, moved);
        foreach (Direction side in Direction.Values)
            if (FindSide(axis, side) is { } property)
                result = result.SetValue(FindSide(moved, move(side)), state.GetValue(property));
        return result;
    }

    private BlockState CoverAll(Level level, BlockPos pos, BlockState state)
    {
        DirectionAxis axis = AxisOf(state);
        foreach (Direction side in Direction.Values)
            if (FindSide(axis, side) is { } property && AcceptsSlime(level, pos, state, side))
                state = state.SetValue(property, true);
        return state;
    }

    private static bool IsSlime(ItemInstance held)
    {
        return held.GetItem() == Items.SlimeBall || held.GetItem() is SuperGlueItem;
    }
}
