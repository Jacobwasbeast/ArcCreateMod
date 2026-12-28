using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Notices;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;

namespace ArcCreate.Arms;

public sealed class ArmBlock : KineticBlock
{
    private static readonly AABB s_floorShape = MakeBox(2, 0, 14, 14);
    private static readonly AABB s_ceilingShape = MakeBox(2, 2, 14, 16);
    private static readonly AABB[] s_floorBoxes = { MakeBox(2, 0, 14, 10), MakeBox(3, 0, 13, 14) };
    private static readonly AABB[] s_ceilingBoxes = { MakeBox(2, 6, 14, 16), MakeBox(3, 2, 13, 16) };

    public ArmBlock() : base(Material.Metal)
    {
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(Ceiling, false));
    }

    private static BooleanProperty Ceiling { get; } = new("ceiling");

    public override CogSize Cog => CogSize.Small;

    internal static bool IsOnCeiling(BlockState state) => state.GetBlock() is ArmBlock && state.GetValue(Ceiling);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override DirectionAxis GetRotationAxis(BlockState state) => DirectionAxis.Y;

    public override bool HasShaftTowards(BlockState state, Direction face) => false;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMachines.ArmType.Instantiate();

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return IsOnCeiling(state) ? s_ceilingShape : s_floorShape;
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        foreach (AABB box in IsOnCeiling(state) ? s_ceilingBoxes : s_floorBoxes)
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Ceiling, direction == Direction.Down);
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (placer is ServerPlayer player)
            ArmPackets.AskForPoints(player, pos);
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (level.GetBlockEntity(pos) is not ArmBlockEntity arm)
            return false;
        arm.ChangeOrder();
        if (player is ServerPlayer user)
            PlayerNotice.Tell(user, arm.Order.Key);
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as ArmBlockEntity)?.CheckPower();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is not (WrenchItem or ArmItem);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.GetItemInHand(hand).GetItem() is WrenchItem or ArmItem ||
            level.GetBlockEntity(pos) is not ArmBlockEntity arm)
            return false;
        return arm.GiveItem(player);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as ArmBlockEntity)?.DropItem();
        base.OnRemove(level, pos, state);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState.SetValue(Ceiling, data != 0);

    public override int ConvertBlockStateToLegacyData(BlockState state) => IsOnCeiling(state) ? 1 : 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Ceiling }, 1);
    }

    private static AABB MakeBox(int side, int bottom, int farSide, int top)
    {
        return AABB.NewPermanent(side, bottom, side, farSide, top, farSide).DivideInternalsBy(16.0);
    }
}
