using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Rails;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Blocks.Transport;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Entities.Vehicles;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;

namespace ArcCreate.Contraptions.Mounted;

public sealed class CartAssemblerBlock : BaseRailBlock, IEntityBlock, IWrenchable, IStrippable
{
    private const float SoundRange = 16.0f;

    private static readonly BoxSet s_alongZ = new((0, 12, 0, 16, 16, 16), (-2, 0, 1, 18, 14, 15));
    private static readonly BoxSet s_alongX = new((0, 12, 0, 16, 16, 16), (1, 0, -2, 15, 14, 18));
    private static readonly BoxSet s_playerAlongZ = new((0, 0, 1, 16, 16, 15));
    private static readonly BoxSet s_playerAlongX = new((1, 0, 0, 15, 16, 16));
    private static readonly BoxSet s_full = new((0, 0, 0, 16, 16, 16));

    private static readonly EnumProperty<RailShape> s_shape = new("shape", typeof(RailShape),
        new HashSet<RailShape> { RailShape.NorthSouth, RailShape.EastWest });

    private static readonly EnumProperty<AssemblerRail> s_rail = new("rail_type", typeof(AssemblerRail),
        AssemblerRail.All);

    private static readonly AbstractProperty<bool> s_powered =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    public CartAssemblerBlock() : base(true)
    {
        BlockEntity = true;
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(StateDefinition.Any().SetValue(s_shape, RailShape.NorthSouth)
            .SetValue(s_rail, AssemblerRail.Powered).SetValue(s_powered, false).SetValue(Backwards, false));
    }

    public override bool KeepsShape => true;

    private static AbstractProperty<bool> Backwards => ControllerRailBlock.Backwards;

    internal static bool CanAssembleTo(Minecart cart) => cart is MinecartRideable or MinecartFurnace or MinecartChest;

    internal static DirectionAxis GetAxis(BlockState state) => StraightRails.GetPointed(state.GetValue(s_shape)).Axis;

    internal static Item GetRailItem(BlockState state) => state.GetValue(s_rail).Item;

    internal static Direction GetPush(BlockState state)
    {
        return ControllerRailBlock.GetPush(state.GetValue(s_shape), state.GetValue(Backwards));
    }

    internal static CartAction GetAction(BlockState state, Minecart cart)
    {
        return state.GetValue(s_rail).GetAction(state.GetValue(s_powered), cart);
    }

    internal BlockState GetState(AssemblerRail rail, RailShape shape, bool isBackwards)
    {
        return DefaultBlockState.SetValue(s_rail, rail).SetValue(s_shape, shape).SetValue(Backwards, isBackwards);
    }

    public override void OnMinecartPassed(Level level, BlockPos pos, BlockState state, Minecart minecart)
    {
        if (!level.IsClientSide && CanAssembleTo(minecart) &&
            level.GetBlockEntity(pos) is CartAssemblerBlockEntity assembler)
            assembler.Queue(minecart);
    }

    public override AbstractProperty<RailShape> GetShapeProperty() => s_shape;

    public BlockEntity NewBlockEntity(Level level, int data) => CreateMounted.AssemblerType.Instantiate();

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool MayPlace(Level level, BlockPos pos) => false;

    public override BlockState UpdateDir(Level level, BlockPos pos, BlockState state, bool forceUpdate) => state;

    public override void UpdateState(BlockState state, Level level, BlockPos pos, Block block)
    {
        bool isPowered = level.HasNeighborSignal(pos);
        if (state.GetValue(s_powered) != isPowered)
            level.SetBlock(pos, state.SetValue(s_powered, isPowered), UpdateClients, false);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.MayBuild() && FindReplacement(state, player.GetMainHandItem()) != null;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (!player.MayBuild() || FindReplacement(state, held) is not { } rail)
            return false;
        if (level.IsClientSide)
            return true;
        level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, 1.0f, 1.0f, SoundRange);
        level.SetBlockAndUpdate(pos, state.SetValue(s_rail, rail));
        if (player.Abilities.Instabuild)
            return true;
        held.Shrink(1);
        player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(state.GetValue(s_rail).Item));
        return true;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        level.SetBlock(pos, Rotate(state, Rotation.Clockwise90), UpdateAll, false);
        level.UpdateNeighborsAt(pos.Below(), this, false);
        return true;
    }

    public bool Strip(Level level, BlockPos pos, BlockState state, Player player, float hitX, float hitY,
        float hitZ)
    {
        if (!player.Abilities.Instabuild)
            player.Inventory.PlaceItemBackInInventory(level, new ItemInstance(this));
        level.SetBlockAndUpdate(pos,
            state.GetValue(s_rail).GetState(state.GetValue(s_shape), state.GetValue(Backwards)));
        WrenchItem.PlayRemoval(level, pos);
        return true;
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        base.SpawnResources(level, pos, state, chance, lootBonus);
        PopResource(level, pos, new ItemInstance(state.GetValue(s_rail).Item));
    }

    public override PistonPushReaction GetPistonPushReaction(BlockState state) => PistonPushReaction.Block;

    public override AABB GetShape(BlockState state, LevelSource levelSource, BlockPos pos) => GetBoxes(state).Outline;

    public override void GetOutlineAABBs(BlockState state, Level level, BlockPos pos, List<AABB> boxes)
    {
        GetBoxes(state).AddOutlines(pos, boxes);
    }

    public override HitResult Clip(BlockState state, Level level, BlockPos pos, Vec3 from, Vec3 to)
    {
        return GetBoxes(state).Clip(this, pos, from, to);
    }

    public override void AddCollisionAABBs(BlockState state, Level level, BlockPos pos, AABB entityBox,
        List<AABB> collidingBoxes, Entity entity, bool isActualState)
    {
        if (entity is Minecart)
            return;
        BoxSet boxes = s_full;
        if (entity is Player)
            boxes = GetAxis(state) == DirectionAxis.Z ? s_playerAlongZ : s_playerAlongX;
        boxes.AddCollisions(this, pos, entityBox, collidingBoxes);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        if (rotation == Rotation.None)
            return state;
        RailShape shape = StraightRails.Rotate(state.GetValue(s_shape), rotation);
        return Flip(state.SetValue(s_shape, shape), StraightRails.FlipsWhenRotated(shape, rotation));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return mirror.Type == MirrorType.None
            ? state
            : Flip(state, StraightRails.FlipsWhenMirrored(state.GetValue(s_shape), mirror));
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { s_shape, s_rail, s_powered, Backwards }, 4);
    }

    private static AssemblerRail FindReplacement(BlockState state, ItemInstance held)
    {
        AssemblerRail rail = held.IsEmpty() ? null : AssemblerRail.Find(held.GetItem());
        return rail == state.GetValue(s_rail) ? null : rail;
    }

    private static BlockState Flip(BlockState state, bool isFlipped)
    {
        return isFlipped ? state.SetValue(Backwards, !state.GetValue(Backwards)) : state;
    }

    private static BoxSet GetBoxes(BlockState state) => GetAxis(state) == DirectionAxis.Z ? s_alongZ : s_alongX;
}
