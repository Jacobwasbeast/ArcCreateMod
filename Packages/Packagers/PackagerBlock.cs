using System.Collections.Generic;
using ArcCreate.Decoration;
using ArcCreate.Kinetics;
using ArcCreate.Machines;
using ArcCreate.Shapes;
using ArcCreate.Stock.Links;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Containers;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;

namespace ArcCreate.Packages.Packagers;

public class PackagerBlock : PropertyBlock, IEntityBlock, IWorldlyContainerHolder, IWrenchable
{
    private const int FullSignal = 15;
    private const float PlopVolume = 0.25f;
    private const float PlopPitch = 1.25f;
    private const float PickUpVolume = 0.2f;
    private const float SoundRange = 16.0f;

    private static readonly HashSet<Item> s_attachable = new();

    public PackagerBlock() : this(Facing, Powered, Linked)
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Linked, false));
    }

    protected PackagerBlock(params Property[] properties) : base(Material.Metal, properties)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Powered, false));
    }

    protected static DirectionProperty Facing => TurnableBlock.Facing;

    protected static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    private static AbstractProperty<bool> Linked { get; } = (AbstractProperty<bool>)BooleanProperty.Create("linked");

    internal static void LetAttach(Item item) => s_attachable.Add(item);

    internal static Direction FacingOf(BlockState state)
    {
        return state.GetBlock() is PackagerBlock ? state.GetValue(Facing) : Direction.UP;
    }

    internal static bool IsPowered(BlockState state)
    {
        return state.GetBlock() is PackagerBlock && state.GetValue(Powered);
    }

    internal static bool IsLinked(BlockState state) => state.GetBlock() is PackagerBlock block && block.HasLink(state);

    internal static void SetLinked(Level level, BlockPos pos, bool isLinked)
    {
        BlockState state = level.GetBlockState(pos);
        if (state.GetBlock() is PackagerBlock && state.GetValue(Linked) != isLinked)
            level.SetBlockAndUpdate(pos, state.SetValue(Linked, isLinked));
    }

    internal static Direction FindFacing(LevelSource level, BlockPos pos, Direction clicked, LivingEntity placer)
    {
        foreach (Direction side in PlacementAssist.SortByLook(placer, clicked))
        {
            BlockPos target = pos.Relative(side);
            if (level.GetBlockEntity(target) is { } entity && PackagerTarget.CanServe(entity) &&
                HoldsItems(level, target, entity))
                return side.GetOpposite();
        }

        Direction look = Direction.GetNearestLookingDirection(placer);
        return placer.IsSneaking() ? look : look.GetOpposite();
    }

    public virtual BlockEntity NewBlockEntity(Level level, int data) => CreatePackages.PackagerType.Instantiate();

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos)
    {
        return (level.GetBlockEntity(pos) as PackagerBlockEntity)?.Slot;
    }

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool IsCubeShaped(BlockState state) => false;

    public override bool IsTopSolidBlocking(BlockState state) => FaceSupport.IsTopFull(state);

    public override bool IsSolidRender(BlockState state) => false;

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Powered, level.HasNeighborSignal(pos))
            .SetValue(Facing, FindFacing(level, pos, direction, placer));
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.GetMainHandItem().GetItem() is not WrenchItem && level.GetBlockEntity(pos) is
            PackagerBlockEntity packager && (packager.CanTakeBox || CanFeed(packager, player.GetMainHandItem()));
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        if (tooltipData.Level.GetBlockEntity(tooltipData.BlockPos) is not PackagerBlockEntity packager)
            return null;
        if (packager.CanTakeBox)
            return StringId.TooltipsCollect;
        return CanFeed(packager, tooltipData.ItemInstance) ? StringId.TooltipsOpen : null;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is WrenchItem || CanAttach(state, held))
            return false;
        if (level.IsClientSide || level.GetBlockEntity(pos) is not PackagerBlockEntity packager)
            return true;
        if (packager.CanTakeBox)
        {
            MachineItems.Give(player, level, packager.TakeBox());
            level.PlaySound(null, pos, SoundEvents.ItemPickup, SoundSource.Players, PickUpVolume,
                1.0f + level.Random.NextFloat(), SoundRange);
        }
        else if (CanFeed(packager, held))
        {
            packager.Receive(held.Split(1));
            if (held.IsEmpty())
                player.SetItemInHand(hand, ItemInstance.Empty);
            level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, PlopVolume, PlopPitch,
                SoundRange);
        }

        return true;
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (level.IsClientSide)
            return;
        bool isPowered = level.HasNeighborSignal(pos);
        if (isPowered == IsPowered(state))
            return;
        level.SetBlock(pos, state.SetValue(Powered, isPowered), UpdateClients, false);
        if (isPowered)
            (level.GetBlockEntity(pos) as PackagerBlockEntity)?.Activate();
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as PackagerBlockEntity)?.DropContents();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) is PackagerBlockEntity { IsOccupied: true } ? FullSignal : 0;
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        BlockState turned = state.SetValue(Facing, AxisMath.Turn(FacingOf(state), face.Axis));
        return turned != state && level.SetBlockAndUpdate(pos, turned);
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return state.SetValue(Facing, mirror.Apply(FacingOf(state)));
    }

    protected virtual bool HasLink(BlockState state) => state.GetValue(Linked);

    protected virtual bool CanAttach(BlockState state, ItemInstance held)
    {
        return s_attachable.Contains(held.GetItem()) &&
               !(held.GetItem() is BlockItem { Block: StockLinkBlock } && HasLink(state));
    }

    private static bool CanFeed(PackagerBlockEntity packager, ItemInstance held)
    {
        return PackageItem.IsPackage(held) && !packager.IsOccupied && packager.CanReceive(held);
    }

    private static bool HoldsItems(LevelSource level, BlockPos pos, BlockEntity entity)
    {
        return entity.Level != null && Arc.Api.Transfer.ItemStorage.Sided.Find(entity.Level, pos, null) != null;
    }
}
