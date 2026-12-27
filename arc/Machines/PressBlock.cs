using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Machines;

public sealed class PressBlock : HorizontalKineticBlock
{
    public PressBlock() : base(Material.Stone)
    {
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool CanStand(Level level, BlockPos pos, BlockState state) => ProcessorShape.CanStand(level, pos);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.PressType.Instantiate();

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        ProcessorShape.AddTo(this, pos, entityBox, collidingBoxes, entity);
    }
}
