using System.Collections.Generic;
using ArcCreate.Logistics;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Copycats;

public sealed class CopycatStepBlock : CopycatBlock
{
    private static readonly SidedBoxes s_bottom = new((0.0, 0.0, 0.0, 16.0, 8.0, 8.0));
    private static readonly SidedBoxes s_top = new((0.0, 8.0, 0.0, 16.0, 16.0, 8.0));
    private static readonly Dictionary<Direction, (BoxSet Bottom, BoxSet Top)> s_boxes = MakeBoxes();

    public CopycatStepBlock(bool isClear) : base(isClear, Facing, Half, Light)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.South)
            .SetValue(Half, TrapDoorBlock.Bottom).SetValue(Light, 0));
    }

    private static AbstractProperty<Direction> Facing => HorizontalDirectionalBlock.FacingProperty;
    private static AbstractProperty<TrapDoorBlockHalf> Half => TrapDoorBlock.Half;

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    internal static bool IsTop(BlockState state) => state.GetValue(Half) == TrapDoorBlock.Top;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        bool isTop = direction == Direction.Down || direction != Direction.UP && hitY > 0.5f;
        return DefaultBlockState.SetValue(Facing, placer.GetDirection())
            .SetValue(Half, isTop ? TrapDoorBlock.Top : TrapDoorBlock.Bottom);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    internal override bool IsAlike(BlockState state, BlockState other)
    {
        return other.GetBlock() is CopycatStepBlock && FacingOf(state) == FacingOf(other) &&
               IsTop(state) == IsTop(other);
    }

    internal override bool CanHide(BlockState state, Direction face)
    {
        return face.Axis == DirectionAxis.Y ? IsTop(state) == (face == Direction.UP) : FacingOf(state) == face;
    }

    internal override bool Covers(BlockState state, BlockState other, Direction side)
    {
        if (other.GetBlock() is not CopycatStepBlock)
            return false;
        bool isVertical = side.Axis == DirectionAxis.Y;
        if (IsTop(state) != IsTop(other))
            return isVertical && side == Direction.UP == IsTop(state);
        if (isVertical)
            return false;
        Direction facing = FacingOf(state);
        return facing.GetOpposite() == FacingOf(other) && side == facing ||
               FacingOf(other) == facing && side.Axis != facing.Axis;
    }

    internal override bool CanJoin(BlockState state, BlockState other, BlockPos pos, BlockPos otherPos)
    {
        Direction facing = FacingOf(state);
        if (pos.Equals(otherPos.Relative(facing)) || other.GetBlock() is not CopycatStepBlock)
            return false;
        int height = pos.Y - otherPos.Y;
        if (height != 0)
            return Covers(other, state, height > 0 ? Direction.UP : Direction.Down);
        return Covers(state, other, facing) || IsAlike(state, other) && GetOffset(pos, otherPos, facing.Axis) == 0;
    }

    internal override bool IsApart(BlockState state, BlockState other, BlockPos pos, BlockPos otherPos, Direction face)
    {
        if (other.GetBlock() is not CopycatStepBlock)
            return true;
        if (IsTop(state) != IsTop(other))
            return pos.Y == otherPos.Y;
        Direction facing = FacingOf(state);
        int offset = GetOffset(pos, otherPos, facing.Axis);
        return facing == FacingOf(other).GetOpposite() && (offset == 0 || offset == facing.StepX + facing.StepZ);
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        (BoxSet bottom, BoxSet top) = s_boxes[FacingOf(state)];
        return IsTop(state) ? top : bottom;
    }

    protected override BlockState CopyShape(BlockState from, BlockState to)
    {
        return to.SetValue(Facing, FacingOf(from)).SetValue(Half, from.GetValue(Half));
    }

    protected override bool Extend(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        float hitX, float hitY, float hitZ)
    {
        DirectionAxis along = FacingOf(state).GetClockWise().Axis;
        int longest = EquipmentSettings.AssistRange.Value;
        foreach (Direction side in PlacementAssist.SortByDistance(hitX, hitY, hitZ))
        {
            if (side.Axis != along)
                continue;
            BlockPos last = pos;
            int count = 0;
            while (count < longest && IsAlike(state, level.GetBlockState(last.Relative(side))))
            {
                last = last.Relative(side);
                count++;
            }

            if (count < longest && level.GetBlockState(last.Relative(side)).GetMaterial().IsReplaceable())
                return PlaceAlike(level, state, player, hand, last, side);
        }

        return false;
    }

    private static Dictionary<Direction, (BoxSet Bottom, BoxSet Top)> MakeBoxes()
    {
        var boxes = new Dictionary<Direction, (BoxSet, BoxSet)>();
        foreach (Direction facing in DirectionPlane.Horizontal.Iterator())
            boxes.Add(facing, (new BoxSet(s_bottom.Get(facing)), new BoxSet(s_top.Get(facing))));
        return boxes;
    }
}
