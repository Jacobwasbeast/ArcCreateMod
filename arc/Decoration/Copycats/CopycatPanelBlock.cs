using System.Collections.Generic;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Copycats;

public sealed class CopycatPanelBlock : CopycatBlock
{
    private const double Depth = 3.0;
    private static readonly BoxSet[] s_boxes =
    {
        new((0.0, 16.0 - Depth, 0.0, 16.0, 16.0, 16.0)), new((0.0, 0.0, 0.0, 16.0, Depth, 16.0)),
        new((0.0, 0.0, 16.0 - Depth, 16.0, 16.0, 16.0)), new((0.0, 0.0, 0.0, 16.0, 16.0, Depth)),
        new((16.0 - Depth, 0.0, 0.0, 16.0, 16.0, 16.0)), new((0.0, 0.0, 0.0, Depth, 16.0, 16.0))
    };

    public CopycatPanelBlock(bool isClear) : base(isClear, Facing, Light)
    {
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.UP).SetValue(Light, 0));
    }

    private static DirectionProperty Facing { get; } = new("facing", new HashSet<Direction>(Direction.Values));

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, Direction.FromVec3(placer.GetViewVector(1.0f)).GetOpposite());
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    internal override bool AcceptsAnyway(BlockState material)
    {
        return CopycatMaterials.IsBars(material) || CopycatMaterials.IsTrapdoor(material);
    }

    internal override bool IsAlike(BlockState state, BlockState other)
    {
        return other.GetBlock() is CopycatPanelBlock && FacingOf(state) == FacingOf(other);
    }

    internal override bool CanHide(BlockState state, Direction face) => FacingOf(state).GetOpposite() == face;

    internal override bool Covers(BlockState state, BlockState other, Direction side)
    {
        if (other.GetBlock() is not CopycatPanelBlock)
            return false;
        Direction facing = FacingOf(state);
        return facing.GetOpposite() == FacingOf(other) && side == facing ||
               FacingOf(other) == facing && side.Axis != facing.Axis;
    }

    internal override bool Hides(BlockState state, BlockState other, BlockState material, BlockState otherMaterial,
        Direction side)
    {
        if (CopycatMaterials.IsBars(material) && CopycatMaterials.IsBars(otherMaterial))
            return IsAlike(state, other);
        return CopycatMaterials.Blend(material, otherMaterial) && Covers(state, other, side.GetOpposite());
    }

    internal override bool CanJoin(BlockState state, BlockState other, BlockPos pos, BlockPos otherPos)
    {
        Direction facing = FacingOf(state);
        if (otherPos.Equals(pos.Relative(facing)))
            return false;
        int offset = GetOffset(pos, otherPos, facing.Axis);
        if (other.GetBlock() is not CopycatPanelBlock)
            return offset != -GetStep(facing);
        return Covers(state, other, facing) || IsAlike(state, other) && offset == 0;
    }

    internal override bool IsApart(BlockState state, BlockState other, BlockPos pos, BlockPos otherPos, Direction face)
    {
        Direction facing = FacingOf(state);
        if (other.GetBlock() is not CopycatPanelBlock)
            return facing != face.GetOpposite();
        int offset = GetOffset(pos, otherPos, facing.Axis);
        return facing == FacingOf(other).GetOpposite() && (offset == 0 || offset != GetStep(facing));
    }

    protected override BoxSet GetBoxes(BlockState state) => s_boxes[FacingOf(state).Data3D];

    protected override BlockState CopyShape(BlockState from, BlockState to) => to.SetValue(Facing, FacingOf(from));

    protected override BlockState Prepare(BlockState material, BlockState state, Player player, float hitY)
    {
        if (!CopycatMaterials.IsTrapdoor(material))
            return material;
        Direction facing = FacingOf(state);
        if (facing.Axis != DirectionAxis.Y)
            return material.SetValue(TrapDoorBlock.Open, true).SetValue(TrapDoorBlock.Facing, facing)
                .SetValue(TrapDoorBlock.Half, hitY > 0.5f ? TrapDoorBlock.Top : TrapDoorBlock.Bottom);
        if (facing == Direction.Down)
            material = material.SetValue(TrapDoorBlock.Half, TrapDoorBlock.Top);
        return material.SetValue(TrapDoorBlock.Facing, player.GetDirection()).SetValue(TrapDoorBlock.Open, false);
    }

    protected override bool Extend(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        float hitX, float hitY, float hitZ)
    {
        foreach (Direction side in PlacementAssist.SortByDistance(hitX, hitY, hitZ))
            if (side.Axis != FacingOf(state).Axis &&
                level.GetBlockState(pos.Relative(side)).GetMaterial().IsReplaceable())
                return PlaceAlike(level, state, player, hand, pos, side);
        return true;
    }

    private static int GetStep(Direction facing) => facing.StepX + facing.StepY + facing.StepZ;
}
