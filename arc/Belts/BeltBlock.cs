using System.Collections.Generic;
using ArcCreate.Kinetics;
using ArcCreate.Logistics;
using ArcCreate.Logistics.Tunnels;
using ArcCreate.Machines;
using ArcCreate.Packages;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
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
    private const float CasingPitch = 0.8f;
    private const float PickupVolume = 0.2f;
    private const float SoundRange = 16.0f;

    public BeltBlock() : base(Material.Wool)
    {
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Slope, BeltSlope.Horizontal).SetValue(Part, BeltPart.Start)
            .SetValue(Casing, BeltCasing.None).SetValue(Covered, false));
    }

    internal static EnumProperty<BeltSlope> Slope { get; } = new("slope", typeof(BeltSlope), new HashSet<BeltSlope>
    {
        BeltSlope.Horizontal, BeltSlope.Upward, BeltSlope.Downward, BeltSlope.Vertical, BeltSlope.Sideways
    });

    internal static EnumProperty<BeltPart> Part { get; } = new("part", typeof(BeltPart), new HashSet<BeltPart>
    {
        BeltPart.Start, BeltPart.Middle, BeltPart.End, BeltPart.Pulley
    });

    private static EnumProperty<BeltCasing> Casing { get; } = new("cased", typeof(BeltCasing), new HashSet<BeltCasing>
    {
        BeltCasing.None, BeltCasing.Andesite, BeltCasing.Brass
    });

    private static BooleanProperty Covered { get; } = new("covered");

    internal static bool IsBelt(BlockState state) => state.GetBlock() is BeltBlock;

    internal static BeltSlope SlopeOf(BlockState state) => state.GetValue(Slope);

    internal static BeltPart PartOf(BlockState state) => state.GetValue(Part);

    internal static BeltCasing CasingOf(BlockState state) => state.GetValue(Casing);

    internal static BlockState WithCasing(BlockState state, BeltCasing casing)
    {
        return IsBelt(state) ? state.SetValue(Casing, casing) : state;
    }

    internal static bool IsCovered(BlockState state) => state.GetValue(Covered);

    internal static bool HasPulley(BlockState state) => PartOf(state) != BeltPart.Middle;

    internal static BlockState With(BlockState state, Direction facing, BeltSlope slope)
    {
        return state.SetValue(FacingProperty, facing).SetValue(Slope, slope);
    }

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

    public override BlockRenderShape GetRenderShape(BlockState state)
    {
        return CasingOf(state) == BeltCasing.None ? BlockRenderShape.Invisible : BlockRenderShape.Model;
    }

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("casing", CasingOf(state) == BeltCasing.None ? "false" : "true");
        identity.Set("waterlogged", "false");
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return BeltShapes.GetOutline(SlopeOf(state), FacingOf(state), CasingOf(state) != BeltCasing.None);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        BeltSlope slope = SlopeOf(state);
        if (CasingOf(state) != BeltCasing.None && BeltShapes.FindCasing(slope, PartOf(state), FacingOf(state)) is
                { } casing)
            AddCollisionAABB(pos, entityBox, collidingBoxes, casing);
        if (!slope.IsDiagonal)
        {
            AddCollisionAABB(pos, entityBox, collidingBoxes, BeltShapes.GetOutline(slope, FacingOf(state), false));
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
        ItemInstance loose = LooseItems.Find(entity);
        if (loose.IsEmpty())
        {
            belt.Riders.Board(entity, pos, PartOf(state));
            return;
        }

        int segment = ((BeltBlockEntity)level.GetBlockEntity(pos)).Index;
        if (level.IsClientSide || entity.Yd > 0.0 ||
            !LooseItems.Settle(entity, pos.X + 0.5, pos.Y + LandedItems.RestingHeight, pos.Z + 0.5) ||
            TunnelBlock.IsTunnel(level.GetBlockState(pos.Above())) || !belt.Items.CanInsert(segment, Direction.UP))
            return;
        belt.Items.Drop(segment, loose.Copy());
        entity.Remove();
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        ItemInstance held = player.GetMainHandItem();
        return held.IsEmpty() || CanAddPulley(state, held) || TryGetPaint(held, out _) ||
               BeltCasing.Of(held) != BeltCasing.None || PackageItem.IsPackage(held);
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

        if (PackageItem.IsPackage(held))
        {
            if (!level.IsClientSide && SlopeOf(state).Carries && belt.Controller is { } path &&
                path.Items.CanInsert(belt.Index, Direction.UP))
            {
                path.Items.Drop(belt.Index, held.Copy());
                player.SetItemInHand(hand, ItemInstance.Empty);
            }

            return true;
        }

        if (CanAddPulley(state, held))
        {
            if (!level.IsClientSide)
                AddPulley(level, pos, state, belt, player, held);
            return true;
        }

        BeltCasing casing = BeltCasing.Of(held);
        if (casing != BeltCasing.None)
        {
            if (!level.IsClientSide)
                Encase(level, pos, casing);
            return true;
        }

        return TryGetPaint(held, out DyeColor color) && (level.IsClientSide ? belt.Color != color : belt.Dye(color));
    }

    public override bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        if (CasingOf(state) != BeltCasing.None)
        {
            SetCasing(level, pos, state, BeltCasing.None);
            return true;
        }

        if (PartOf(state) != BeltPart.Pulley || level.GetBlockEntity(pos) is not BeltBlockEntity belt)
            return false;
        belt.Reorient(state.SetValue(Part, BeltPart.Middle));
        if (!player.Abilities.Instabuild)
            MachineItems.Give(player, level, new ItemInstance(Item.ByBlock(CreateMod.Shaft)));
        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (level.IsClientSide)
            return;
        BlockState covered = state.SetValue(Covered,
            CasingOf(state) != BeltCasing.None && BeltShapes.IsCoveredBy(level, pos.Above(), SlopeOf(state)));
        if (covered != state)
            level.SetBlock(pos, covered, UpdateClients, false);
        if (fromPos != pos.Above())
            TunnelBlock.Settle(level, pos.Above());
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
        return new BlockStateDefinition(this, new Property[] { FacingProperty, Slope, Part, Casing, Covered }, 5);
    }

    internal static void Encase(Level level, BlockPos pos, BeltCasing casing)
    {
        BlockState state = level.GetBlockState(pos);
        if (!IsBelt(state) || CasingOf(state) == casing)
            return;
        SetCasing(level, pos, state, casing);
        SoundType sound = casing.Block.GetSoundType();
        level.PlaySound(null, pos, sound.PlaceSound, SoundSource.Blocks, (sound.Volume + 1.0f) / 2.0f,
            sound.Pitch * CasingPitch, SoundRange);
    }

    private static void SetCasing(Level level, BlockPos pos, BlockState state, BeltCasing casing)
    {
        if (level.IsClientSide)
            return;
        if (CasingOf(state).Block is { } removed)
            level.LevelEvent(LevelEvent.ParticlesDestroyBlock, pos, GetStateId(removed.DefaultBlockState));
        level.SetBlock(pos, state.SetValue(Casing, casing).SetValue(Covered,
            casing != BeltCasing.None && BeltShapes.IsCoveredBy(level, pos.Above(), SlopeOf(state))), UpdateAll, false);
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
