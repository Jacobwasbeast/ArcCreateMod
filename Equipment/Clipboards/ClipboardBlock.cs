using System;
using ArcCreate.Decoration;
using ArcCreate.Machines;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.Crafting;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Clipboards;

public sealed class ClipboardBlock : AttachedBlock, IEntityBlock
{
    private static readonly DirectionalBoxes s_boxes = new((3.0, 0.0, 1.0, 13.0, 1.0, 15.0));
    private static readonly BoxSet s_floorAcross = new((1.0, 0.0, 3.0, 15.0, 1.0, 13.0));
    private static readonly BoxSet s_ceilingAcross = new((1.0, 15.0, 3.0, 15.0, 16.0, 13.0));

    public ClipboardBlock() : base(Material.Wood, Written)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Written, false));
    }

    internal static event Action<Player, BlockPos> Opening;

    private static AbstractProperty<bool> Written { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("written");

    internal static void ShowWriting(Level level, BlockPos pos, bool isWritten)
    {
        BlockState state = level.GetBlockState(pos);
        if (!level.IsClientSide && state.GetBlock() is ClipboardBlock && state.GetValue(Written) != isWritten)
            level.SetBlockAndUpdate(pos, state.SetValue(Written, isWritten));
    }

    public BlockEntity NewBlockEntity(Level level, int data) => CreateClipboards.ClipboardType.Instantiate();

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        BlockState state = base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer);
        return FaceOf(state) == GrindstoneBlock.Wall ? state : state.SetValue(Facing, FacingOf(state).GetOpposite());
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (!level.IsClientSide && Find(level, pos) is { } clipboard)
            ClipboardItem.Unpack(itemInstance, clipboard);
    }

    public override bool TestUse() => true;

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsOpen;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking())
            Collect(level, pos, player);
        else if (level.IsClientSide)
            Opening?.Invoke(player, pos);
        return true;
    }

    public override void Attack(Level level, BlockPos pos, Player player) => Collect(level, pos, player);

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return Find(level, pos) is { } clipboard ? ClipboardItem.Make(clipboard, this) : new ItemInstance(this);
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && Find(level, pos) is { } clipboard && level.Random.NextFloat() <= chance)
            PopResource(level, pos, ClipboardItem.Make(clipboard, this));
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (blockEntity is ClipboardBlockEntity clipboard)
            PopResource(level, pos, ClipboardItem.Make(clipboard, this));
    }

    protected override bool Holds(Level level, BlockPos pos, Direction side)
    {
        return !level.GetBlockState(pos.Relative(side)).GetMaterial().IsReplaceable();
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        Direction outward = OutwardOf(state);
        if (outward.Axis != DirectionAxis.Y || FacingOf(state).Axis != DirectionAxis.X)
            return s_boxes.Get(outward);
        return outward == Direction.UP ? s_floorAcross : s_ceilingAcross;
    }

    private static ClipboardBlockEntity Find(LevelSource level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) as ClipboardBlockEntity;
    }

    private void Collect(Level level, BlockPos pos, Player player)
    {
        if (level.IsClientSide || player is not ServerPlayer { Connection: not null } ||
            Find(level, pos) is not { } clipboard)
            return;
        ItemInstance item = ClipboardItem.Make(clipboard, this);
        if (!level.DestroyBlock(pos, false))
            return;
        if (player.Inventory.GetSelected()?.IsEmpty() != false)
            player.Inventory.SetItem((uint)player.Inventory.Selected, item);
        else
            MachineItems.Give(player, level, item);
    }
}
