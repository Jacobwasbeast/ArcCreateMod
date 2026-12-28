using ArcCreate.Breaking;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Drills;

public sealed class DrillBlock : FacingKineticBlock
{
    private const double Depth = 12.0;
    private static readonly FacingBoxes s_boxes = new(Depth);

    public DrillBlock() : base(Material.Stone)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMachines.DrillType.Instantiate();

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return s_boxes.Get(FacingOf(state));
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        ContactDamage.Hurt(level, pos, entity, MachineDamage.Drill);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        (level.GetBlockEntity(pos) as DrillBlockEntity)?.RetryNextTick();
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }
}
