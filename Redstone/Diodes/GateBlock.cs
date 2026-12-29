using System;
using ArcCreate.Decoration;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.Redstone;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using ConsolesForever.Sounds;
using ConsolesForever.Util.Text;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Redstone.Diodes;

public abstract class GateBlock : DiodeBlock, IWrenchable
{
    private const int High = -1;
    private const int VeryHigh = -2;
    private const int ExtremelyHigh = -3;
    private const float ClickVolume = 0.3f;
    private const float OnPitch = 0.6f;
    private const float OffPitch = 0.5f;
    private const float SoundRange = 16.0f;

    private readonly Property[] _properties;

    protected GateBlock(params Property[] others) : base(false)
    {
        _properties = Combine(others);
        StoresAllStates = true;
        DerivedInit();
        RegisterDefaultState(DefaultBlockState.SetValue(FacingProperty, Direction.North).SetValue(Powered, false)
            .SetValue(Powering, false));
    }

    protected static AbstractProperty<bool> Powered { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powered");

    protected static AbstractProperty<bool> Powering { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("powering");

    protected abstract int Delay { get; }

    protected virtual AbstractProperty<bool> Switch => Powering;

    internal static bool IsPowered(BlockState state) => state.GetValue(Powered);

    internal static bool IsPowering(BlockState state) => state.GetValue(Powering);

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, _properties, (uint)_properties.Length);
    }

    public override BlockState GetBlockState(int data) => DefaultBlockState;

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override Item GetResource(BlockState state, Random random, int lootBonus) => Item.ByBlock(this);

    public override ItemInstance GetCloneItemInstance(Level level, BlockPos pos, BlockState state)
    {
        return new ItemInstance(Item.ByBlock(this));
    }

    public override int GetTurnOnDelay(BlockState state) => Delay;

    public override BlockState GetOnBlock(BlockState state) => state.SetValue(Powered, true);

    public override BlockState GetOffBlock(BlockState state) => state.SetValue(Powered, false);

    public override bool IsOn(BlockState state) => IsPowering(state);

    public override bool ConnectsToRedstone(BlockState state, Direction direction)
    {
        return direction != null && direction.Axis == HorizontalBlock.FacingOf(state).Axis;
    }

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        UpdateNeighborsInFront(level, pos, state);
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide)
            base.NeighborChanged(state, level, pos, block, fromPos);
    }

    public override void CheckTickOnNeighbor(Level level, BlockPos pos, BlockState state)
    {
        bool isPowered = IsPowered(state);
        if (isPowered != ShouldTurnOn(level, pos, state))
            Schedule(level, pos, state, isPowered);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        bool hasInput = ShouldTurnOn(level, pos, state);
        if (IsPowered(state))
        {
            if (!hasInput)
                Change(level, pos, GetOffBlock(state));
            return;
        }

        Change(level, pos, GetOnBlock(state));
        if (!hasInput)
            level.AddToTickNextTick(pos, this, Delay, VeryHigh);
    }

    public override bool TestUse() => true;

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

    public override BlockState Rotate(BlockState state, Rotation rotation)
    {
        return state.SetValue(FacingProperty, rotation.Rotate(HorizontalBlock.FacingOf(state)));
    }

    public override BlockState Mirror(BlockState state, Mirror mirror)
    {
        return Rotate(state, mirror.GetRotation(HorizontalBlock.FacingOf(state)));
    }

    public bool Turn(Level level, BlockPos pos, BlockState state, Direction face, Player player)
    {
        return face.Axis == DirectionAxis.Y && CanSurvive(level, pos, state) &&
               level.SetBlock(pos, Rotate(state, Rotation.Clockwise90), UpdateAll, false);
    }

    protected virtual bool CanSwitch(BlockState state) => true;

    protected void Schedule(Level level, BlockPos pos, BlockState state, bool isTurningOff)
    {
        if (level.IsBlockToBeTickedAt(pos, this))
            return;
        int priority = isTurningOff ? VeryHigh : High;
        level.AddToTickNextTick(pos, this, Delay, ShouldPrioritize(level, pos, state) ? ExtremelyHigh : priority);
    }

    protected void Change(Level level, BlockPos pos, BlockState state)
    {
        level.SetBlock(pos, state, UpdateClients, false);
        UpdateNeighborsInFront(level, pos, state);
    }

    private static Property[] Combine(Property[] others)
    {
        var properties = new Property[others.Length + 3];
        properties[0] = Powered;
        properties[1] = Powering;
        properties[2] = FacingProperty;
        Array.Copy(others, 0, properties, 3, others.Length);
        return properties;
    }
}
