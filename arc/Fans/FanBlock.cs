using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Fans;

public sealed class FanBlock : FacingKineticBlock
{
    public FanBlock() : base(Material.Stone)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.FanType.Instantiate();

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        (level.GetBlockEntity(pos) as FanBlockEntity)?.ScheduleRebuild();
    }
}
