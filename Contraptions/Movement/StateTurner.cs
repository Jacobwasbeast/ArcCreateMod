using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;

namespace ArcCreate.Contraptions.Movement;

internal static class StateTurner
{
    private const int HalfTurn = 2;

    internal static BlockState Turn(BlockState state, StructureTransform transform)
    {
        Block block = state.GetBlock();
        if (transform.Quarters == 0)
            return state;
        if (transform.Axis == DirectionAxis.Y)
        {
            if (block is BellBlock && state.GetValue(BellBlock.Attachment) == BellBlock.DoubleWall)
                state = state.SetValue(BellBlock.Attachment, BellBlock.SingleWall);
            return block.Rotate(state, Rotation.Values[transform.Quarters]);
        }

        if (block is StairBlock)
            return TurnStairs(state, transform);
        if (block is LeverBlock)
            return TurnLever(state, transform);
        if (HasFace(state))
            return TurnFace(state, transform);
        foreach (Property property in state.GetProperties())
        {
            if (property is AbstractProperty<Direction> facing && HasAll(facing, Direction.Values.Count))
                return state.SetValue(facing, transform.Turn(state.GetValue(facing)));
            if (property is AbstractProperty<DirectionAxis> axis && HasAll(axis, DirectionAxis.Values.Length))
                return state.SetValue(axis, transform.Turn(AxisMath.Positive(state.GetValue(axis))).Axis);
        }

        return transform.Quarters == HalfTurn ? TurnOver(state, transform) : state;
    }

    private static bool HasAll(Property property, int count) => property.GetPossibleValues().Count == count;

    private static BlockState TurnOver(BlockState state, StructureTransform transform)
    {
        Block block = state.GetBlock();
        foreach (Property property in state.GetProperties())
            if (property is AbstractProperty<Direction> facing && state.GetValue(facing).Axis == transform.Axis)
                return state;
        state = block.Rotate(state, Rotation.Clockwise180);
        if (block is HalfSlabBlock slab && !slab.IsFullSize())
            state = state.SetValue(HalfSlabBlock.Type,
                state.GetValue(HalfSlabBlock.Type) == HalfSlabBlock.Bottom ? HalfSlabBlock.Top : HalfSlabBlock.Bottom);
        return state;
    }

    private static BlockState TurnStairs(BlockState state, StructureTransform transform)
    {
        if (state.GetValue(StairBlock.Facing).Axis == transform.Axis)
            return transform.Quarters == HalfTurn ? FlipStairs(state) : state;
        for (int i = 0; i < transform.Quarters; i++)
        {
            Direction facing = state.GetValue(StairBlock.Facing);
            bool isBottom = state.GetValue(StairBlock.Half) == StairBlockHalf.Bottom;
            state = AxisMath.IsPositive(facing) ^ isBottom ^ facing.Axis == DirectionAxis.Z
                ? FlipStairs(state)
                : state.SetValue(StairBlock.Facing, facing.GetOpposite());
        }

        return state;
    }

    private static BlockState FlipStairs(BlockState state)
    {
        return state.SetValue(StairBlock.Half,
            state.GetValue(StairBlock.Half) == StairBlockHalf.Bottom ? StairBlockHalf.Top : StairBlockHalf.Bottom);
    }

    private static BlockState TurnLever(BlockState state, StructureTransform transform)
    {
        Direction facing = transform.Turn(state.GetValue(LeverBlock.Facing).Direction);
        Direction along = transform.Axis == DirectionAxis.Z ? Direction.West : Direction.South;
        return state.SetValue(LeverBlock.Facing, LeverDirection.FromFacing(facing, along));
    }

    private static bool HasFace(BlockState state)
    {
        foreach (Property property in state.GetProperties())
            if (property == GrindstoneBlock.Face)
                return true;
        return false;
    }

    private static BlockState TurnFace(BlockState state, StructureTransform transform)
    {
        AbstractProperty<Direction> facingProperty = HorizontalDirectionalBlock.FacingProperty;
        Direction facing = state.GetValue(facingProperty);
        AttachFace face = state.GetValue(GrindstoneBlock.Face);
        Direction outward = face == GrindstoneBlock.Floor ? Direction.UP :
            face == GrindstoneBlock.Ceiling ? Direction.Down : facing;
        Direction turned = transform.Turn(outward);
        if (turned.Axis == DirectionAxis.Y)
            return state.SetValue(facingProperty, transform.Axis == DirectionAxis.Z ? Direction.West : Direction.South)
                .SetValue(GrindstoneBlock.Face,
                    turned == Direction.UP ? GrindstoneBlock.Floor : GrindstoneBlock.Ceiling);
        return state.SetValue(facingProperty, turned).SetValue(GrindstoneBlock.Face, GrindstoneBlock.Wall);
    }
}
