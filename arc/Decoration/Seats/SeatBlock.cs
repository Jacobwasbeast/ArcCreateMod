using System.Collections.Generic;
using ArcCreate.Settings.Server;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Mobs;
using ConsolesForever.Entities.Mobs.Animals;
using ConsolesForever.Entities.Mobs.Monsters;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Util.Text;

namespace ArcCreate.Decoration.Seats;

public sealed class SeatBlock : BoxedBlock
{
    private const float Softness = 0.5f;
    private const double Bounce = 0.66;
    private const double LooseBounce = 0.8;
    private const double LeashReach = 10.0;

    private static readonly BoxSet s_shape = new((0.0, 0.0, 0.0, 16.0, 8.0, 16.0));
    private static readonly BoxSet s_mobShape = new((0.0, 0.0, 0.0, 16.0, 6.0, 16.0));
    private static readonly BoxSet s_playerShape = new((0.0, 0.0, 0.0, 16.0, 3.0, 16.0));

    private readonly DyeColor _color;

    public SeatBlock(DyeColor color) : base(Material.Wood)
    {
        _color = color;
        IsRailBlock = true;
    }

    internal static bool IsTaken(Level level, BlockPos pos) => FindSeat(level, pos) != null;

    internal static Entity FindRider(Level level, BlockPos pos)
    {
        if (FindSeat(level, pos) is not { } seat)
            return null;
        foreach (System.WeakReference<Entity> passenger in seat.GetPassengers())
            if (passenger.LockRef() is { } rider)
                return rider;
        return null;
    }

    internal static bool CanSeat(Entity entity)
    {
        return entity is LivingEntity and not Shulker and not Player &&
               (entity is not IEnemy || WorldRules.IsOn(entity.Level, WorldRules.SeatsMonsters));
    }

    internal static void Seat(Level level, BlockPos pos, Entity entity)
    {
        if (level.IsClientSide)
            return;
        var seat = new SeatEntity(level);
        seat.SetPos(pos.X + 0.5, pos.Y, pos.Z + 0.5);
        level.AddEntity(seat);
        entity.StartRiding(seat, true);
        if (entity is TamableAnimal pet)
            pet.SetSitting(true);
    }

    public override bool CanContainLiquid(BlockState state) => true;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        (entity is Player ? s_playerShape : s_mobShape).AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override void FallOn(Level level, BlockPos pos, Entity entity, float fallDistance)
    {
        base.FallOn(level, pos, entity, fallDistance * Softness);
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        var pos = new BlockPos(entity.X, entity.Y, entity.Z);
        if (CanSeat(entity) && !IsTaken(level, pos))
        {
            if (level.GetBlockState(pos).GetBlock() == this)
                Seat(level, pos, entity);
            return;
        }

        if (entity.IsSneaking())
            base.UpdateEntityAfterFallOn(level, entity);
        else if (entity.Yd < 0.0)
            entity.Yd *= -Bounce * (entity is LivingEntity ? 1.0 : LooseBounce);
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        DyeColor color = DyeItem.GetColor(tooltipData.ItemInstance?.GetItem());
        return color != null && color != _color ? StringId.TooltipsDye : StringId.TooltipsSit;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking())
            return false;
        DyeColor color = DyeItem.GetColor(player.GetItemInHand(hand).GetItem());
        if (color != null && color != _color)
        {
            if (!level.IsClientSide)
                level.SetBlock(pos, CreateSeats.Seats[color.BlockData].DefaultBlockState, UpdateAll, false);
            return true;
        }

        if (FindSeat(level, pos) is { } seat)
        {
            if (seat.HasPassenger(EntityType.Player))
                return false;
            if (level.IsClientSide)
                return true;
            seat.EjectPassengers();
            player.StartRiding(seat);
            return true;
        }

        if (!level.IsClientSide)
            Seat(level, pos, FindLeashed(level, player) ?? player);
        return true;
    }

    protected override BoxSet GetBoxes(BlockState state) => s_shape;

    internal static Entity FindSitting(Level level, BlockPos pos)
    {
        return FindSeat(level, pos) is { Passengers.Count: > 0 } seat ? seat.Passengers[0].LockRef() : null;
    }

    private static SeatEntity FindSeat(Level level, BlockPos pos)
    {
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(SeatEntity),
                     AABB.NewTemp(pos.X, pos.Y, pos.Z, pos.X + 1.0, pos.Y + 1.0, pos.Z + 1.0)))
            if (!entity.Removed)
                return (SeatEntity)entity;
        return null;
    }

    internal static Entity FindLeashed(Level level, Player player)
    {
        foreach (Entity entity in level.GetEntitiesOfClass(typeof(Mob), player.BoundingBox.Grow(LeashReach)))
            if (((Mob)entity).GetLeashHolder() == player && CanSeat(entity))
                return entity;
        return null;
    }
}
