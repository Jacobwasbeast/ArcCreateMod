using ArcCreate.Settings.Server;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Decoration;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Metalwork;

public sealed class MetalLadderBlock : LadderBlock, IWrenchable
{
    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        return FindFacing(level, pos, direction) != null;
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, FindFacing(level, pos, direction) ?? Direction.North);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (CanHang(level, pos, state.GetValue(Facing)))
            return;
        SpawnResources(level, pos, state, 0);
        level.RemoveBlock(pos);
    }

    public override bool ShouldRenderFace(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        BlockState beside = levelSource.GetBlockState(pos.Relative(direction));
        if (direction.Axis != DirectionAxis.Y)
            return beside.GetMaterial().BlocksMotion();
        bool isJoined = direction == Direction.UP
            ? beside.GetBlock() is LadderBlock
            : beside.GetBlock() is MetalLadderBlock;
        return !isJoined && !beside.IsSolidRender();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking() || !player.Abilities.MayBuild ||
            player.GetItemInHand(hand).GetItem() is not BlockItem { Block: MetalLadderBlock })
            return false;
        Direction along = player.XRot < 0.0f ? Direction.UP : Direction.Down;
        BlockPos last = pos;
        for (int count = 0; count < EquipmentSettings.AssistRange.Value; count++)
        {
            BlockPos next = last.Relative(along);
            BlockState beside = level.GetBlockState(next);
            if (beside.GetBlock() is not LadderBlock)
                return beside.GetMaterial().IsReplaceable() && CanHang(level, next, state.GetValue(Facing)) &&
                       PlacementAssist.Place(player, level, hand, last, along);
            last = next;
        }

        return false;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (face.Axis != DirectionAxis.Y)
            return false;
        Direction turned = state.GetValue(Facing).GetClockWise();
        return CanHang(level, pos, turned) &&
               level.SetBlock(pos, state.SetValue(Facing, turned), UpdateAll, false);
    }

    private Direction FindFacing(Level level, BlockPos pos, Direction direction)
    {
        if (direction.Axis != DirectionAxis.Y && CanHang(level, pos, direction))
            return direction;
        BlockState against = level.GetBlockState(pos.Relative(direction.GetOpposite()));
        if (against.GetBlock() is LadderBlock && CanHang(level, pos, against.GetValue(Facing)))
            return against.GetValue(Facing);
        foreach (Direction side in DirectionPlane.Horizontal.Iterator())
            if (CanHang(level, pos, side))
                return side;
        return null;
    }

    private bool CanHang(Level level, BlockPos pos, Direction facing)
    {
        BlockState above = level.GetBlockState(pos.Above());
        return CanAttachTo(level, pos.Relative(facing.GetOpposite()), facing) ||
               above.GetBlock() == this && above.GetValue(Facing) == facing;
    }
}
