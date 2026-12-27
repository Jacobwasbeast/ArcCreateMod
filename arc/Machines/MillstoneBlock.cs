using System.Collections.Generic;
using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;

namespace ArcCreate.Machines;

public sealed class MillstoneBlock : KineticBlock, IWorldlyContainerHolder
{
    private const double BaseTop = 6.0 / 16.0;
    private const double Low = 2.0 / 16.0;
    private const double High = 14.0 / 16.0;
    private static readonly AABB s_base = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, BaseTop, 1.0);
    private static readonly AABB s_top = AABB.NewPermanent(Low, BaseTop, Low, High, 1.0, High);

    public MillstoneBlock() : base(Material.Stone)
    {
    }

    public override CogSize Cog => CogSize.Small;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override DirectionAxis GetRotationAxis(BlockState state) => DirectionAxis.Y;

    public override bool HasShaftTowards(BlockState state, Direction face) => face == Direction.Down;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.MillstoneType.Instantiate();

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_base);
        AddCollisionAABB(pos, entityBox, collidingBoxes, s_top);
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as MillstoneBlockEntity)?.Inventory;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is MillstoneBlockEntity millstone)
            Containers.DropContents(level, pos, millstone.Inventory);
        base.OnRemove(level, pos, state);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        if (level.IsClientSide || entity is not ItemEntity dropped || dropped.Removed)
            return;
        var pos = new BlockPos(entity.X, entity.Y, entity.Z);
        var millstone = (level.GetBlockEntity(pos) ?? level.GetBlockEntity(pos.Below())) as MillstoneBlockEntity;
        if (millstone == null)
            return;
        ItemInstance stack = dropped.GetItem().Copy();
        millstone.Inventory.Insert(stack);
        if (stack.IsEmpty())
            dropped.Remove();
        else if (stack.GetCount() < dropped.GetItem().GetCount())
            dropped.SetItem(stack);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().IsEmpty();
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!player.GetItemInHand(hand).IsEmpty())
            return false;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not MillstoneBlockEntity millstone)
            return true;
        MachineInventory inventory = millstone.Inventory;
        if (!inventory.TakeResults(stack => player.Inventory.PlaceItemBackInInventory(level, stack)))
            inventory.TakeInputs(stack => player.Inventory.PlaceItemBackInInventory(level, stack));
        return true;
    }
}
