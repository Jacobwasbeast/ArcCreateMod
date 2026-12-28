using System;
using System.Collections.Generic;
using ArcCreate.Logistics;
using ArcCreate.Shapes;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Crushing;

public sealed class CrusherBlock : BaseEntityBlock, IWorldlyContainerHolder, IPassingItems
{
    private const double Open = 3.0 / 16.0;
    private const double SlowAlong = 0.05;
    private const double SlowAcross = 0.25;

    private static readonly BooleanProperty s_valid = new("valid");
    private static readonly AABB[] s_shapes =
    {
        AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0 - Open, 1.0), AABB.NewPermanent(0.0, Open, 0.0, 1.0, 1.0, 1.0),
        AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 1.0, 1.0 - Open), AABB.NewPermanent(0.0, 0.0, Open, 1.0, 1.0, 1.0),
        AABB.NewPermanent(0.0, 0.0, 0.0, 1.0 - Open, 1.0, 1.0), AABB.NewPermanent(Open, 0.0, 0.0, 1.0, 1.0, 1.0)
    };

    public CrusherBlock() : base(Material.Metal)
    {
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(s_valid, false)
            .SetValue(DirectionalBlock.FacingProperty, Direction.Down));
    }

    internal static Direction OutputOf(BlockState state) => state.GetValue(DirectionalBlock.FacingProperty);

    internal BlockState GetState(Direction output, bool isValid)
    {
        return DefaultBlockState.SetValue(DirectionalBlock.FacingProperty, output).SetValue(s_valid, isValid);
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.CrusherType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Invisible;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool MayPick(BlockState state, bool includeLiquid) => false;

    public override bool MayPick() => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Items.Air;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        Direction output = OutputOf(state);
        if (state.GetValue(s_valid))
        {
            if (entity == null)
                return;
            if (output != Direction.UP && CrushedEntities.HasJustLeft(entity, pos))
                return;
            if (level.GetBlockEntity(pos) is CrusherBlockEntity crusher && crusher.IsCrushing(entity))
                return;
        }

        AddCollisionAABB(pos, entityBox, collidingBoxes, s_shapes[output.Data3D]);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!state.GetValue(s_valid) || level.GetBlockEntity(pos) is not CrusherBlockEntity crusher)
            return;
        crusher.TryCatch(entity);
        if (!crusher.IsCrushing(entity))
            return;
        DirectionAxis axis = OutputOf(state).Axis;
        entity.MakeStuckInBlock(state, axis == DirectionAxis.X ? SlowAlong : SlowAcross,
            axis == DirectionAxis.Y ? SlowAlong : SlowAcross, axis == DirectionAxis.Z ? SlowAlong : SlowAcross);
    }

    public override void AnimateTick(BlockState state, Level level, BlockPos pos, Random random)
    {
        if (state.GetValue(s_valid))
            level.AddParticle(ParticleType.ParticleCrit, pos.X + random.NextFloat(), pos.Y + random.NextFloat(),
                pos.Z + random.NextFloat(), 0.0, 0.0, 0.0, Array.Empty<int>());
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as CrusherBlockEntity)?.Inventory;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is CrusherBlockEntity crusher)
            Containers.DropContents(level, pos, crusher.Inventory);
        base.OnRemove(level, pos, state);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(DirectionalBlock.FacingProperty, rotation.Rotate(OutputOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(DirectionalBlock.FacingProperty, mirror.Apply(OutputOf(state)));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { s_valid, DirectionalBlock.FacingProperty }, 2);
    }
}
