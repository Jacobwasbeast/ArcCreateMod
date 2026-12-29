using ArcCreate.Decoration;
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
using ConsolesForever.Sounds;
using ConsolesForever.Util.Math;
using DirectionalBlock = ArcCreate.Decoration.DirectionalBlock;

namespace ArcCreate.Redstone.Links;

public sealed class RedstoneLinkBlock : DirectionalBlock, IWrenchable, IEntityBlock
{
    private const int FullSignal = 15;
    private const float SetVolume = 0.25f;
    private const float SetPitch = 0.1f;
    private const float SoundRange = 16.0f;

    private static readonly DirectionalBoxes s_walls = new((3.0, 0.0, 1.0, 13.0, 3.0, 15.0));
    private static readonly DirectionalBoxes s_floors = new((2.0, 0.0, 2.0, 14.0, 3.0, 14.0));

    public RedstoneLinkBlock() : base(Material.Wood, Powered, Receiver)
    {
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false).SetValue(Receiver, false));
    }

    private static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    private static AbstractProperty<bool> Receiver { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("receiver");

    internal static bool IsReceiver(BlockState state) => state.GetValue(Receiver);

    public BlockEntity NewBlockEntity(Level level, int data) => CreateLinks.LinkType.Instantiate();

    public override bool ConnectsToRedstone(BlockState state, Direction direction) => direction != null;

    public override AABB GetClipAABB(BlockState state, LevelSource levelSource, BlockPos pos)
    {
        return GetShape(state, levelSource, pos);
    }

    public override bool IsPathfindable(BlockState state, LevelSource levelSource, BlockPos pos,
        PathComputationType type) => false;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer) => Face(direction);

    public override bool MayPlace(Level level, BlockPos pos, Direction direction)
    {
        return base.MayPlace(level, pos, direction) && CanSurvive(level, pos, Face(direction));
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return !level.GetBlockState(pos.Relative(FacingOf(state).GetOpposite())).GetMaterial().IsReplaceable();
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance item)
    {
        Transmit(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        if (fromPos == pos.Relative(FacingOf(state).GetOpposite()) && !CanSurvive(level, pos, state))
            level.DestroyBlock(pos, true);
        else if (!level.IsBlockToBeTickedAt(pos, this))
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (IsReceiver(state))
            return;
        Transmit(level, pos, state);
        UpdateNeighbours(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        if (!level.IsClientSide)
            (level.GetBlockEntity(pos) as RedstoneLinkBlockEntity)?.Gauges.DisconnectAll();
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
        UpdateNeighbours(level, pos, state);
    }

    public override bool IsSignalSource(BlockState state) => IsReceiver(state) && state.GetValue(Powered);

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return IsReceiver(state) && levelSource.GetBlockEntity(pos) is RedstoneLinkBlockEntity link
            ? link.ReceivedPower
            : 0;
    }

    public override int GetDirectSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return FacingOf(state) == direction ? GetSignal(state, levelSource, pos, direction) : 0;
    }

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (player.IsSneaking())
        {
            Switch(level, pos, state);
            return true;
        }

        ItemInstance held = player.GetItemInHand(hand);
        if (held.GetItem() is WrenchItem || LinkSlots.FindHit(state, hitX, hitY, hitZ) is not { } isFirst)
            return false;
        if (level.IsClientSide)
            return true;
        if (level.GetBlockEntity(pos) is RedstoneLinkBlockEntity link)
            link.SetFrequency(isFirst, new Frequency(held));
        level.PlaySound(null, pos, SoundEvents.ItemframeAddItem, SoundSource.Blocks, SetVolume, SetPitch, SoundRange);
        return true;
    }

    bool IWrenchable.Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        Switch(level, pos, state);
        return true;
    }

    internal static void UpdateNeighbours(Level level, BlockPos pos, BlockState state)
    {
        level.UpdateNeighborsAt(pos, level.GetBlockState(pos).GetBlock(), false);
        BlockPos attached = pos.Relative(FacingOf(state).GetOpposite());
        level.UpdateNeighborsAt(attached, level.GetBlockState(attached).GetBlock(), false);
    }

    internal static bool MatchPower(Level level, BlockPos pos, BlockState state, bool isPowered)
    {
        return state.GetValue(Powered) != isPowered &&
               level.SetBlockAndUpdate(pos, state.SetValue(Powered, isPowered));
    }

    protected override BoxSet GetBoxes(BlockState state)
    {
        Direction facing = FacingOf(state);
        return (facing.Axis == DirectionAxis.Y ? s_floors : s_walls).Get(facing);
    }

    internal static void Transmit(Level level, BlockPos pos, BlockState state)
    {
        if (level.IsClientSide || IsReceiver(state))
            return;
        var link = level.GetBlockEntity(pos) as RedstoneLinkBlockEntity;
        if ((link == null ? false : link.Gauges.IsAnySatisfied()) is not { } isSatisfied)
            return;
        int power = isSatisfied ? FullSignal : level.GetBestNeighborSignal(pos);
        if (state.GetValue(Powered) != power > 0)
            level.SetBlock(pos, state.SetValue(Powered, power > 0), UpdateClients, false);
        link?.Transmit(power);
    }

    private void Switch(Level level, BlockPos pos, BlockState state)
    {
        if (level.IsClientSide || level.GetBlockEntity(pos) is not RedstoneLinkBlockEntity link)
            return;
        bool wasReceiver = IsReceiver(state);
        level.SetBlock(pos, state.SetValue(Receiver, !wasReceiver).SetValue(Powered, level.HasNeighborSignal(pos)),
            UpdateAll, false);
        link.Transmit(wasReceiver ? 0 : level.GetBestNeighborSignal(pos));
        level.AddToTickNextTick(pos, this, 1);
    }
}
