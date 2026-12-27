using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Kinetics;
using ArcCreate.Logistics.Filters;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Util;

namespace ArcCreate.Redstone.Detectors;

public abstract class DetectorBlock : PropertyBlock, IWrenchable, IEntityBlock, IDustFixture
{
    protected const int FullSignal = 15;

    private readonly bool _hasSlotBelow;

    protected DetectorBlock(bool hasSlotBelow, Property extra) : base(Material.Stone, Facing, Target, extra)
    {
        _hasSlotBelow = hasSlotBelow;
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North)
            .SetValue(Target, GrindstoneBlock.Wall));
    }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    private static AbstractProperty<AttachFace> Target { get; } = EnumProperty<AttachFace>.Create("target",
        typeof(AttachFace), new List<AttachFace>(GrindstoneBlock.Faces), Predicates<AttachFace>.AlwaysTrue);

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal static Direction TargetOf(BlockState state)
    {
        AttachFace target = state.GetValue(Target);
        if (target == GrindstoneBlock.Wall)
            return FacingOf(state);
        return target == GrindstoneBlock.Ceiling ? Direction.UP : Direction.Down;
    }

    internal static BlockState Aim(BlockState state, Direction target)
    {
        if (target.Axis == DirectionAxis.Y)
            return state.SetValue(Target,
                target == Direction.UP ? GrindstoneBlock.Ceiling : GrindstoneBlock.Floor);
        return state.SetValue(Target, GrindstoneBlock.Wall).SetValue(Facing, target);
    }

    public abstract BlockEntity NewBlockEntity(Level level, int data);

    public abstract bool ConnectsToDust(BlockState state, Direction direction);

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction target = null;
        foreach (Direction side in PlacementAssist.SortByLook(placer, direction))
        {
            if (!CanWatch(level, pos.Relative(side)))
                continue;
            target = side;
            break;
        }

        if (target == null)
        {
            Direction look = Direction.GetNearestLookingDirection(placer);
            target = placer.IsSneaking() ? look : look.GetOpposite();
        }

        return Aim(DefaultBlockState.SetValue(Facing, placer.GetDirection()), target);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool TestUse() => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return FilterClick.Use(level, pos, player, hand, FindSlot(state, direction), hitX, hitY, hitZ);
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockState turned;
        if (face.Axis == DirectionAxis.Y)
            turned = Rotate(state, Rotation.Clockwise90);
        else
        {
            Direction target = AxisMath.Turn(TargetOf(state), face.Axis);
            turned = Aim(state, AxisMath.IsPositive(face) ? target : target.GetOpposite());
        }

        return turned != state && level.SetBlockAndUpdate(pos, turned);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    internal FilterSlot? FindSlot(BlockState state, Direction side) => DetectorSlots.Find(state, side, _hasSlotBelow);

    protected virtual bool CanWatch(Level level, BlockPos pos)
    {
        return StoredItems.ExistAt(level, pos) || StoredFluids.ExistAt(level, pos);
    }
}
