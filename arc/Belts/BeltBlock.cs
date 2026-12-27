using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Building;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Items.Materials;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;

namespace ArcCreate.Belts;

public sealed class BeltBlock : HorizontalKineticBlock, IWorldlyContainerHolder
{
    private const float TakeReach = 0.55f;
    private const float PickupVolume = 0.2f;
    private const float SoundRange = 16.0f;

    public BeltBlock() : base(Material.Wool)
    {
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Slope, BeltSlope.Horizontal).SetValue(Part, BeltPart.Start));
    }

    internal static EnumProperty<BeltSlope> Slope { get; } = new("slope", typeof(BeltSlope), new HashSet<BeltSlope>
    {
        BeltSlope.Horizontal, BeltSlope.Upward, BeltSlope.Downward, BeltSlope.Vertical, BeltSlope.Sideways
    });

    internal static EnumProperty<BeltPart> Part { get; } = new("part", typeof(BeltPart), new HashSet<BeltPart>
    {
        BeltPart.Start, BeltPart.Middle, BeltPart.End, BeltPart.Pulley
    });

    internal static bool IsBelt(BlockState state) => state.GetBlock() is BeltBlock;

    internal static BeltSlope SlopeOf(BlockState state) => state.GetValue(Slope);

    internal static BeltPart PartOf(BlockState state) => state.GetValue(Part);

    internal static bool HasPulley(BlockState state) => PartOf(state) != BeltPart.Middle;

    public override DirectionAxis GetRotationAxis(BlockState state)
    {
        if (SlopeOf(state) == BeltSlope.Sideways)
            return DirectionAxis.Y;
        return FacingOf(state).Axis == DirectionAxis.X ? DirectionAxis.Z : DirectionAxis.X;
    }

    public override bool HasShaftTowards(BlockState state, Direction face)
    {
        return HasPulley(state) && face.Axis == GetRotationAxis(state);
    }

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateMod.BeltType.Instantiate();

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return BeltShapes.GetOutline(SlopeOf(state), FacingOf(state));
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        BeltSlope slope = SlopeOf(state);
        if (!slope.IsDiagonal)
        {
            AddCollisionAABB(pos, entityBox, collidingBoxes, GetShape(state, level, pos));
            return;
        }

        bool riding = entity != null && FindController(level, pos) is { } belt && belt.Riders.Contains(entity);
        foreach (AABB box in BeltShapes.GetSlope(slope, PartOf(state), FacingOf(state), riding))
            AddCollisionAABB(pos, entityBox, collidingBoxes, box);
    }

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return SlopeOf(state).Carries ? (level.GetBlockEntity(pos) as BeltBlockEntity)?.Container : null;
    }

    public override void UpdateEntityAfterFallOn(Level level, Entity entity)
    {
        base.UpdateEntityAfterFallOn(level, entity);
        var pos = new BlockPos(entity);
        if (!IsBelt(level.GetBlockState(pos)))
            pos = pos.Below();
        BlockState state = level.GetBlockState(pos);
        if (IsBelt(state))
            EntityInside(level, pos, state, entity);
    }

    public override void EntityInside(Level level, BlockPos pos, BlockState state, Entity entity)
    {
        if (!SlopeOf(state).Carries || !BeltRiders.CanRide(entity) || FindController(level, pos) is not { } belt)
            return;
        if (entity is not ItemEntity dropped)
        {
            belt.Riders.Board(entity, pos, PartOf(state));
            return;
        }

        int segment = ((BeltBlockEntity)level.GetBlockEntity(pos)).Index;
        if (level.IsClientSide || dropped.Yd > 0.0 || !belt.Items.CanInsert(segment, Direction.UP))
            return;
        belt.Items.Drop(segment, dropped.GetItem().Copy());
        dropped.Remove();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        return held.IsEmpty() || CanAddPulley(state, held) || TryGetPaint(held, out _);
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!player.Abilities.MayBuild || level.GetBlockEntity(pos) is not BeltBlockEntity belt)
            return false;
        ItemInstance held = player.GetItemInHand(hand);
        if (held.IsEmpty())
        {
            if (!level.IsClientSide)
                TakeItems(level, pos, belt, player);
            return true;
        }

        if (CanAddPulley(state, held))
        {
            if (!level.IsClientSide)
                AddPulley(level, pos, state, belt, player, held);
            return true;
        }

        return TryGetPaint(held, out DyeColor color) && (level.IsClientSide ? belt.Color != color : belt.Dye(color));
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (PartOf(state) != BeltPart.Pulley || level.GetBlockEntity(pos) is not BeltBlockEntity belt)
            return false;
        belt.Reorient(state.SetValue(Part, BeltPart.Middle));
        if (!player.Abilities.Instabuild)
            MachineItems.Give(player, level, new ItemInstance(Item.ByBlock(CreateMod.Shaft)));
        return true;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide && level.GetBlockEntity(pos) is BeltBlockEntity belt)
            BeltChain.Dismantle(level, belt, state);
        base.OnRemove(level, pos, state);
    }

    public override Item GetResource(BlockState state, Random random, int lootBonus) => CreateMod.BeltConnector;

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        base.SpawnResources(level, pos, state, chance, lootBonus);
        if (!level.IsClientSide && HasPulley(state))
            PopResource(level, pos, new ItemInstance(Item.ByBlock(CreateMod.Shaft)));
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(CreateMod.BeltConnector);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return KeepEnds(state, base.Rotate(state, rotation));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror) => KeepEnds(state, base.Mirror(state, mirror));

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { FacingProperty, Slope, Part }, 3);
    }

    private static BeltBlockEntity FindController(Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as BeltBlockEntity)?.Controller;
    }

    private static bool CanAddPulley(BlockState state, ItemInstance held)
    {
        return !HasPulley(state) && held.GetItem() == Item.ByBlock(CreateMod.Shaft);
    }

    private static bool TryGetPaint(ItemInstance held, out DyeColor color)
    {
        color = DyeItem.GetColor(held.GetItem());
        return color != null || held.GetItem() == Items.WaterBucket;
    }

    private static void TakeItems(Level level, BlockPos pos, BeltBlockEntity belt, Player player)
    {
        if (belt.Controller is { } controller && controller.Items.TakeNear(belt.Index + 0.5f, TakeReach,
                stack => MachineItems.Give(player, level, stack)))
            level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, PickupVolume,
                1.0f + level.Random.NextFloat(), SoundRange);
    }

    private static void AddPulley(Level level, BlockPos pos, BlockState state, BeltBlockEntity belt, Player player,
        ItemInstance shaft)
    {
        if (!player.Abilities.Instabuild)
            shaft.Shrink(1);
        level.SetBlock(pos, state.SetValue(Part, BeltPart.Pulley), UpdateAll, false);
        belt.ScheduleConnect();
    }

    private static BlockState KeepEnds(BlockState before, BlockState after)
    {
        if (SlopeOf(before) != BeltSlope.Vertical ||
            AxisMath.IsPositive(FacingOf(before)) == AxisMath.IsPositive(FacingOf(after)))
            return after;
        if (PartOf(before) == BeltPart.Start)
            return after.SetValue(Part, BeltPart.End);
        return PartOf(before) == BeltPart.End ? after.SetValue(Part, BeltPart.Start) : after;
    }
}
