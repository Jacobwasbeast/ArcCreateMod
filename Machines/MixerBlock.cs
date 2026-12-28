using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Machines;

public sealed class MixerBlock : KineticBlock
{
    public MixerBlock() : base(Material.Stone)
    {
    }

    internal override (float From, float To) SpinRing => (0.75f, 0.85f);

    public override CogSize Cog => CogSize.Small;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override DirectionAxis GetRotationAxis(BlockState state) => DirectionAxis.Y;

    public override bool HasShaftTowards(BlockState state, Direction face) => false;

    public override bool CanStand(Level level, BlockPos pos, BlockState state) => ProcessorShape.CanStand(level, pos);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.MixerType.Instantiate();

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        ProcessorShape.AddTo(this, pos, entityBox, collidingBoxes, entity);
    }
}
