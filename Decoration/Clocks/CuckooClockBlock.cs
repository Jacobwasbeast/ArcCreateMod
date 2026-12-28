using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Decoration.Clocks;

public sealed class CuckooClockBlock : HorizontalKineticBlock
{
    private const double Margin = 1.0 / 16.0;
    private static readonly AABB s_shape =
        AABB.NewPermanent(Margin, 0.0, Margin, 1.0 - Margin, 1.0 + 3.0 * Margin, 1.0 - Margin);

    public CuckooClockBlock(bool isMysterious) : base(Material.Wood)
    {
        IsMysterious = isMysterious;
    }

    internal bool IsMysterious { get; }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateClocks.ClockType.Instantiate();

    public override bool HasShaftTowards(BlockState state, Direction face) => face == FacingOf(state).GetOpposite();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_shape);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = FindShaft(level, pos, false) ?? placer.GetDirection();
        return DefaultBlockState.SetValue(FacingProperty, shaft.GetOpposite());
    }

    public override bool TriggerEvent(BlockState state, Level level, BlockPos pos, int eventId, int eventParam)
    {
        return level.GetBlockEntity(pos)?.TriggerEvent(eventId, eventParam) ?? false;
    }
}
