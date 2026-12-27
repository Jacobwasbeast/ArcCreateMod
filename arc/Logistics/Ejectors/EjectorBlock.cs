using ArcCreate.Kinetics;
using ArcCreate.Logistics.Depots;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Client.Players;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Server.Players;

namespace ArcCreate.Logistics.Ejectors;

public sealed class EjectorBlock : HorizontalKineticBlock, IWorldlyContainerHolder
{
    private const double PlateHeight = 15.0 / 16.0;
    private const double Centred = 0.25;
    private const double PullSpeed = 0.125;

    private static readonly AABB s_shape = AABB.NewPermanent(0.0, 0.0, 0.0, 1.0, 13.0 / 16.0, 1.0);

    public EjectorBlock() : base(Material.Stone)
    {
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateLogistics.EjectorType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => s_shape;

    public override DirectionAxis GetRotationAxis(BlockState state) => FacingOf(state).GetClockWise().Axis;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == GetRotationAxis(state);

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(FacingProperty, placer.GetDirection().GetOpposite());
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (placer is ServerPlayer player)
            EjectorPackets.AskForTarget(player, pos);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as EjectorBlockEntity)?.CheckPower();
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return DepotHands.FindContainer(level, pos);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return !HoldsWrench(player, InteractionHand.MainHand) && DepotHands.CanUse(level, pos, player);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        return !HoldsWrench(player, hand) && DepotHands.Use(level, pos, player, hand, direction);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        if (!entity.IsAlive() || entity.IsSneaking())
            return;
        if (entity is ItemEntity)
        {
            DepotHands.Catch(level, entity);
            return;
        }

        var pos = new BlockPos(entity);
        if (level.IsClientSide ? entity is not LocalPlayer : entity is Player)
            return;
        if (level.GetBlockEntity(pos) is not EjectorBlockEntity { CanBeSteppedOn: true } ejector ||
            entity.OnGround && Pull(entity, pos))
            return;
        ejector.Trigger();
        if (entity is LocalPlayer player)
            EjectorRide.Trigger(player, pos);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        DepotHands.DropItems(level, pos);
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as EjectorBlockEntity)?.DropFlying(FacingOf(state));
        base.OnRemove(level, pos, state);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return DepotHands.GetSignal(level, pos);
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    private static bool HoldsWrench(Player player, InteractionHand hand)
    {
        return player.GetItemInHand(hand).GetItem() is WrenchItem;
    }

    private static bool Pull(Entity entity, BlockPos pos)
    {
        double x = pos.X + 0.5 - entity.X;
        double y = pos.Y + PlateHeight - entity.Y;
        double z = pos.Z + 0.5 - entity.Z;
        entity.OnGround = false;
        entity.Xd = 0.0;
        entity.Yd = -PullSpeed;
        entity.Zd = 0.0;
        if (x * x + y * y + z * z <= Centred * Centred)
            return false;
        entity.SetPos(entity.X + x / 2.0, entity.Y + y / 2.0, entity.Z + z / 2.0);
        return true;
    }
}
