using System;
using Arc.Api.Transfer;
using ArcCreate.Decoration;
using ArcCreate.Notices;
using ArcCreate.Packages;
using ArcCreate.Settings;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Ai.Pathfinding;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Sounds;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Logistics.Hatches;

public sealed class ItemHatchBlock : HorizontalBlock, IEntityBlock
{
    private const int OpenTime = 10;
    private const float CreakVolume = 0.25f;
    private const float CreakPitch = 1.4f;
    private const float ClankVolume = 0.75f;
    private const float ClankPitch = 1.15f;
    private const float SoundRange = 16.0f;

    private static readonly SidedBoxes s_sides = new((1.0, 0.0, 14.0, 15.0, 16.0, 16.0),
        (2.0, 2.0, 12.2, 14.0, 13.0, 16.0), (2.0, 4.0, 10.2, 14.0, 11.0, 16.0), (2.0, 6.0, 8.2, 14.0, 9.0, 16.0));
    private static readonly BoxSet[] s_boxes = Array.ConvertAll(new[] { 0, 1, 2, 3 },
        side => new BoxSet(s_sides.Get(Direction.From2DDataValue(side).GetOpposite())));

    public ItemHatchBlock() : base(Material.Metal, Facing, Open)
    {
        BlockEntity = true;
        RegisterDefaultState(StateDefinition.Any().SetValue(Facing, Direction.North).SetValue(Open, false));
    }

    private static AbstractProperty<bool> Open { get; } = (AbstractProperty<bool>)BooleanProperty.Create("open");

    public BlockEntity NewBlockEntity(Level level, int data) => CreateLogistics.ItemHatchType.Instantiate();

    protected override BoxSet GetBoxes(BlockState state) => s_boxes[FacingOf(state).Data2D];

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        return direction.Axis != DirectionAxis.Y && base.MayPlace(level, pos, direction);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, direction.GetOpposite());
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return !player.GetMainHandItem().IsEmpty();
    }

    internal static InteractionResult Deposit(Player player, Level level, InteractionHand hand, HitResult hit)
    {
        BlockPos pos = hit.AsBlockPos;
        BlockState state = level.GetBlockState(pos);
        bool takesAll = player.IsSneaking();
        if (state.GetBlock() is not ItemHatchBlock || !SettingRights.MayChange(player) ||
            takesAll && player.GetItemInHand(hand).GetItem() is WrenchItem)
            return InteractionResult.Pass;
        if (player is not ServerPlayer depositor || depositor.Connection == null ||
            level.GetBlockEntity(pos) is not ItemHatchBlockEntity hatch ||
            ItemStorage.Sided.Find(level, pos.Relative(FacingOf(state)), null) is not { } storage)
            return InteractionResult.Success;
        bool deposited = false;
        Inventory inventory = player.Inventory;
        for (int slot = 0; slot < inventory.Items.Size(); slot++)
            if (takesAll ? !Inventory.IsHotbarSlot(slot) : slot == inventory.Selected)
                deposited |= Deposit(inventory, slot, hatch, storage);
        if (!deposited)
            return InteractionResult.Success;
        level.PlaySound(null, pos, SoundEvents.BarrelOpen, SoundSource.Blocks, CreakVolume, CreakPitch, SoundRange);
        level.PlaySound(null, pos, SoundType.NetheriteBlock.PlaceSound, SoundSource.Blocks, ClankVolume, ClankPitch,
            SoundRange);
        level.SetBlockAndUpdate(pos, state.SetValue(Open, true));
        level.AddToTickNextTick(pos, state.GetBlock(), OpenTime);
        PlayerNotice.Tell(depositor,
            takesAll ? "create.item_hatch.deposit_inventory" : "create.item_hatch.deposit_item");
        return InteractionResult.Success;
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (state.GetValue(Open))
            level.SetBlockAndUpdate(pos, state.SetValue(Open, false));
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        (level.GetBlockEntity(pos) as ItemHatchBlockEntity)?.Filter.Drop(level, pos);
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    private static bool CanTake(ItemInstance stack)
    {
        return stack.GetItem().CanFitInsideContainerItems() || PackageItem.IsPackage(stack);
    }

    private static bool Deposit(Inventory inventory, int slot, ItemHatchBlockEntity hatch,
        IStorage<ItemVariant> storage)
    {
        ItemInstance stack = inventory.GetItem((uint)slot);
        if (stack.IsEmpty() || !CanTake(stack) || !hatch.Filter.Accepts(stack) ||
            !ItemStorages.Insert(storage, stack, false, out int moved))
            return false;
        inventory.RemoveItem((uint)slot, moved);
        return true;
    }
}
