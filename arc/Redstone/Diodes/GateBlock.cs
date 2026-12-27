using System;
using ArcCreate.Decoration;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Redstone.Diodes;

public abstract class GateBlock : HorizontalBlock, IDustFixture
{
    private const int High = -1;
    private const int VeryHigh = -2;
    private const int ExtremelyHigh = -3;
    private const float ClickVolume = 0.3f;
    private const float OnPitch = 0.6f;
    private const float OffPitch = 0.5f;
    private const float SoundRange = 16.0f;

    private static readonly BoxSet s_plate = new((0.0, 0.0, 0.0, 16.0, 2.0, 16.0));

    protected GateBlock(params Property[] others) : base(Material.Decoration, Combine(others))
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Facing, Direction.North).SetValue(Powered, false)
            .SetValue(Powering, false));
    }

    protected static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    protected static AbstractProperty<bool> Powering { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powering");

    protected abstract int Delay { get; }

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static bool IsPowering(BlockState state) => state.GetValue(Powering);

    public virtual bool ConnectsToDust(BlockState state, Direction direction)
    {
        return direction.Axis == FacingOf(state).Axis;
    }

    public override BlockFaceShape GetBlockFaceShape(LevelSource levelSource, BlockState state, BlockPos pos,
        Direction direction) => direction == Direction.Down ? BlockFaceShape.Solid : BlockFaceShape.Undefined;

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return DefaultBlockState.SetValue(Facing, placer.GetDirection().GetOpposite());
    }

    public override bool MayPlace(Level level, BlockPos pos)
    {
        return base.MayPlace(level, pos) && CanSurvive(level, pos, DefaultBlockState);
    }

    public override bool CanSurvive(Level level, BlockPos pos, BlockState state)
    {
        return level.GetBlockState(pos.Below()).IsTopSolidBlocking();
    }

    public override void SetPlacedBy(Level level, BlockPos pos, BlockState state, LivingEntity placer,
        ItemInstance item)
    {
        if (HasInput(level, pos, state))
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void OnPlace(Level level, BlockPos pos, BlockState state)
    {
        base.OnPlace(level, pos, state);
        UpdateFront(level, pos, state);
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        UpdateFront(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide)
            return;
        if (CanSurvive(level, pos, state))
        {
            Notice(level, pos, state);
            return;
        }

        SpawnResources(level, pos, state, 0);
        level.RemoveBlock(pos);
        foreach (Direction side in Direction.Values)
            level.UpdateNeighborsAt(pos.Relative(side), this, false);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool hasInput = HasInput(level, pos, state);
        if (IsPowered(state))
        {
            if (!hasInput)
                Change(level, pos, state.SetValue(Powered, false));
            return;
        }

        Change(level, pos, state.SetValue(Powered, true));
        if (!hasInput)
            level.AddToTickNextTick(pos, this, Delay, VeryHigh);
    }

    public override bool IsSignalSource(BlockState state) => true;

    public override int GetSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return FacingOf(state) == direction && IsOn(state) ? SignalMax : SignalNone;
    }

    public override int GetDirectSignal(BlockState state, LevelSource levelSource, BlockPos pos, Direction direction)
    {
        return GetSignal(state, levelSource, pos, direction);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player)
    {
        return player.Abilities.MayBuild && player.GetMainHandItem().GetItem() is not WrenchItem;
    }

    public override string GetInteractTooltip(BlockTooltipDataHolder tooltipData) => StringId.TooltipsUse;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!player.Abilities.MayBuild || player.IsSneaking() ||
            player.GetItemInHand(hand).GetItem() is WrenchItem || !CanSwitch(state))
            return false;
        if (level.IsClientSide)
            return true;
        BlockState switched = state.Cycle(Switch);
        Change(level, pos, switched);
        level.PlaySound(null, pos, SoundEvents.LeverClick, SoundSource.Blocks, ClickVolume,
            switched.GetValue(Switch) ? OnPitch : OffPitch, SoundRange);
        return true;
    }

    protected virtual AbstractProperty<bool> Switch => Powering;

    protected virtual bool CanSwitch(BlockState state) => true;

    protected virtual bool IsOn(BlockState state) => IsPowering(state);

    protected override BoxSet GetBoxes(BlockState state) => s_plate;

    protected virtual void Notice(Level level, BlockPos pos, BlockState state)
    {
        bool isPowered = IsPowered(state);
        if (isPowered != HasInput(level, pos, state))
            Schedule(level, pos, state, isPowered);
    }

    protected void Schedule(Level level, BlockPos pos, BlockState state, bool isTurningOff)
    {
        if (level.IsBlockToBeTickedAt(pos, this))
            return;
        int priority = isTurningOff ? VeryHigh : High;
        level.AddToTickNextTick(pos, this, Delay, LeadsToDiode(level, pos, state) ? ExtremelyHigh : priority);
    }

    protected static bool HasInput(Level level, BlockPos pos, BlockState state)
    {
        return HasInput(level, pos, FacingOf(state));
    }

    protected static bool HasInput(Level level, BlockPos pos, Direction side)
    {
        BlockPos beside = pos.Relative(side);
        if (level.GetSignal(beside, side) > 0)
            return true;
        BlockState neighbour = level.GetBlockState(beside);
        return neighbour.GetBlock() == Blocks.RedstoneWire && neighbour.GetValue(RedStoneWireBlock.Power) > 0;
    }

    protected void Change(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlock(pos, state, UpdateClients, false);
        UpdateFront(level, pos, state);
    }

    private static bool LeadsToDiode(Level level, BlockPos pos, BlockState state)
    {
        Direction front = FacingOf(state).GetOpposite();
        BlockState next = level.GetBlockState(pos.Relative(front));
        return DiodeBlock.IsDiode(next) && next.GetValue(Facing) != front;
    }

    private static Property[] Combine(Property[] others)
    {
        var properties = new Property[others.Length + 3];
        properties[0] = Powered;
        properties[1] = Powering;
        properties[2] = Facing;
        Array.Copy(others, 0, properties, 3, others.Length);
        return properties;
    }

    private void UpdateFront(Level level, BlockPos pos, BlockState state)
    {
        Direction facing = FacingOf(state);
        BlockPos front = pos.Relative(facing.GetOpposite());
        level.NeighborChanged(front, this, pos);
        level.UpdateNeighborsAtExceptFromFacing(front, this, facing);
    }
}
