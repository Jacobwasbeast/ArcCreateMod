using Arc.Api.ScreenHandler;
using ArcCreate.Decoration;
using ArcCreate.Machines;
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
using ConsolesForever.Menus;
using ConsolesForever.Menus.Containers;
using ConsolesForever.Nbt;
using ConsolesForever.Server.Players;
using ConsolesForever.Util.Text;

namespace ArcCreate.Equipment.Toolboxes;

public sealed class ToolboxBlock : BoxedBlock, IEntityBlock, IWorldlyContainerHolder
{
    private static readonly BoxSet s_alongX = new((1.0, 0.0, 4.0, 15.0, 9.0, 12.0));
    private static readonly BoxSet s_alongZ = new((4.0, 0.0, 1.0, 12.0, 9.0, 15.0));

    public ToolboxBlock(DyeColor color) : base(Material.Wood, Facing)
    {
        Color = color;
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Facing, Direction.North));
    }

    internal DyeColor Color { get; }

    private static DirectionProperty Facing => HorizontalDirectionalBlock.FacingProperty;

    internal static Direction FacingOf(BlockState state) => state.GetValue(Facing);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateToolboxes.ToolboxType.Instantiate();

    public IWorldlyContainer GetContainer(BlockState state, Level level, BlockPos pos) => Find(level, pos)?.Inventory;

    public override bool CanContainLiquid(BlockState state) => true;

    public override void GetIdentity(BlockState state, BlockIdentity identity)
    {
        base.GetIdentity(state, identity);
        identity.Set("waterlogged", "false");
    }

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(Facing, rotation.Rotate(FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(FacingOf(state)));
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance itemInstance)
    {
        base.SetPlacedBy(level, pos, state, placer, itemInstance);
        if (level.IsClientSide || Find(level, pos) is not { } toolbox)
            return;
        ToolboxItem.Unpack(itemInstance, toolbox);
        toolbox.Inventory.SetChanged();
    }

    public override bool TestUse() => true;

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => !player.IsSneaking();

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData)
    {
        return FindPaint(tooltipData.ItemInstance) == null ? StringId.TooltipsOpen : StringId.TooltipsDye;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking() || Find(level, pos) is not { } toolbox)
            return false;
        if (level.IsClientSide)
            return true;
        if (FindPaint(player.GetItemInHand(hand)) is { } paint)
            Dye(level, pos, state, toolbox, paint);
        else if (player is ServerPlayer { Connection: not null } server)
            server.OpenHandledScreen(new ToolboxMenuOpening(toolbox));
        return true;
    }

    public override void Attack(Level level, BlockPos pos, Player player)
    {
        if (level.IsClientSide || player is not ServerPlayer { Connection: not null } ||
            Find(level, pos) is not { } toolbox)
            return;
        toolbox.DisconnectAll();
        ItemInstance item = ToolboxItem.Make(toolbox, this);
        if (level.DestroyBlock(pos, false))
            MachineItems.Give(player, level, item);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return Find(level, pos) is { } toolbox ? ToolboxItem.Make(toolbox, this) : new ItemInstance(this);
    }

    public override void SpawnResources(Level level, BlockPos pos, BlockState state, float chance, int lootBonus)
    {
        if (!level.IsClientSide && Find(level, pos) is { } toolbox && level.Random.NextFloat() <= chance)
            PopResource(level, pos, ToolboxItem.Make(toolbox, this));
    }

    public override void PlayerDestroy(Level level, Player player, BlockPos pos, BlockState state,
        BlockEntity blockEntity, ItemInstance tool)
    {
        base.PlayerDestroy(level, player, pos, state, blockEntity, tool);
        if (blockEntity is ToolboxBlockEntity toolbox)
            PopResource(level, pos, ToolboxItem.Make(toolbox, this));
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos)
    {
        return Find(level, pos) is { } toolbox
            ? AbstractContainerMenu.GetRedstoneSignalFromContainer(toolbox.Inventory)
            : 0;
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        return FacingOf(state).Axis == DirectionAxis.Z ? s_alongX : s_alongZ;
    }

    private static ToolboxBlockEntity Find(LevelSource level, BlockPos pos)
    {
        return level.GetBlockEntity(pos) as ToolboxBlockEntity;
    }

    private static void Dye(Level level, BlockPos pos, BlockState state, ToolboxBlockEntity toolbox, DyeColor color)
    {
        CompoundTag tag = toolbox.Save(new CompoundTag());
        level.SetBlockAndUpdate(pos,
            CreateToolboxes.Find(color).DefaultBlockState.SetValue(Facing, FacingOf(state)));
        if (Find(level, pos) is not { } dyed)
            return;
        dyed.Load(tag);
        dyed.Inventory.SetChanged();
    }

    private DyeColor FindPaint(ItemInstance held)
    {
        DyeColor color = DyeItem.GetColor(held?.GetItem());
        return color == Color ? null : color;
    }
}
