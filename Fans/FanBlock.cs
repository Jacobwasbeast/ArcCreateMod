using ArcCreate.Kinetics;
using ArcCreate.Logistics.Chutes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Fans;

public sealed class FanBlock : FacingKineticBlock
{
    public FanBlock() : base(Material.Stone)
    {
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => BlockFaceShape.Solid;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.FanType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        if (IsChute(level, pos.Relative(direction.GetOpposite())))
            return DefaultBlockState.SetValue(Facing, direction.GetOpposite());
        return IsChute(level, pos.Relative(direction))
            ? DefaultBlockState.SetValue(Facing, direction)
            : base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        (level.GetBlockEntity(pos) as FanBlockEntity)?.OnNeighborChanged();
    }

    protected override void OnTurned(Level level, BlockPos pos, BlockState state)
    {
        (level.GetBlockEntity(pos) as FanBlockEntity)?.OnNeighborChanged();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        if (!level.IsClientSide)
            BlowThrough(level, pos, FacingOf(state));
    }

    internal static void BlowThrough(Level level, BlockPos pos, Direction facing)
    {
        if (facing.Axis != DirectionAxis.Y ||
            level.GetBlockEntity(pos.Relative(facing)) is not ChuteBlockEntity chute)
            return;
        if (facing == Direction.Down)
            chute.Air.UpdatePull();
        else
            chute.Air.UpdatePush(1);
    }

    private static bool IsChute(Level level, BlockPos pos) => level.GetBlockState(pos).GetBlock() is BaseChuteBlock;
}
