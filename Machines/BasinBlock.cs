using System.Collections.Generic;
using ArcCreate.Fluids;
using ArcCreate.Shapes;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Sounds;

namespace ArcCreate.Machines;

public sealed class BasinBlock : BaseEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    private const double Rim = 2.0 / 16.0;
    private const double Inner = 14.0 / 16.0;
    private const double ItemFloor = 5.0 / 16.0;
    private const double ItemRimTop = 13.0 / 16.0;
    private const float PickupVolume = 0.2f;
    private const float SoundRange = 16.0f;

    private static readonly AABB[] s_boxes = MakeBoxes(Rim, 1.0);
    private static readonly AABB[] s_itemBoxes = MakeBoxes(ItemFloor, ItemRimTop);

    public BasinBlock() : base(Material.Stone)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.Down));
    }

    internal static DirectionProperty Facing => HopperBlock.Facing;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => FaceSupport.Find(state, direction);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.BasinType.Instantiate();

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player) => false;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        foreach (AABB box in entity is ItemEntity ? s_itemBoxes : s_boxes)
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return base.MayPlace(level, pos) && level.GetBlockEntity(pos.Above()) is not BasinMachineBlockEntity;
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return MachineItems.Find(level, pos)?.Inventory;
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return MachineItems.Find(level, pos)?.Inventory.InputSignal ?? 0;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BasinBlockEntity basin)
            basin.Dismantle();
        base.OnRemove(level, pos, state);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        MachineItems.Catch(level, new BlockPos(entity), entity);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().IsEmpty() || HeldFluid.IsContainer(player, InteractionHand.MainHand);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        bool isEmptyHanded = player.GetItemInHand(hand).IsEmpty();
        if (!isEmptyHanded && !HeldFluid.IsContainer(player, hand))
            return false;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not BasinBlockEntity basin)
            return true;
        if (!isEmptyHanded)
        {
            if (HeldFluid.Pour(player, hand, basin.Fluids, player.IsCreative()).IsBlank)
                HeldFluid.Draw(player, hand, basin.Fluids, player.IsCreative());
            return true;
        }

        if (basin.Empty(player))
            level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, PickupVolume,
                1.0f + level.Random.NextFloat(), SoundRange);
        return true;
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(state.GetValue(Facing)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(state.GetValue(Facing)));
    }

    public override BlockState GetBlockState(int data)
    {
        return DefaultBlockState.SetValue(Facing, Direction.From3DDataValue(data));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => state.GetValue(Facing).Data3D;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Facing }, 1);
    }

    private static AABB[] MakeBoxes(double floor, double top)
    {
        return new[]
        {
            AABB.NewPermanent(Rim, 0.0, Rim, Inner, floor, Inner),
            AABB.NewPermanent(0.0, Rim, 0.0, 1.0, top, Rim),
            AABB.NewPermanent(0.0, Rim, Inner, 1.0, top, 1.0),
            AABB.NewPermanent(0.0, Rim, Rim, Rim, top, Inner),
            AABB.NewPermanent(Inner, Rim, Rim, 1.0, top, Inner)
        };
    }
}
