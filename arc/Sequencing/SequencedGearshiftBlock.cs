using System;
using ArcCreate.Kinetics;
using ArcCreate.Relays;
using ArcCreate.Wrenches;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Entities.Players;
using ConsolesForever.Items;
using ConsolesForever.Levels;
using Random = ConsolesForever.Util.Math.Random;

namespace ArcCreate.Sequencing;

public sealed class SequencedGearshiftBlock : HorizontalAxisKineticBlock
{
    private static readonly BooleanProperty s_vertical = new("vertical");
    private static readonly IntegerProperty s_step = new("state", 0, Sequence.MostSteps);

    public SequencedGearshiftBlock() : base(Material.Stone)
    {
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(s_vertical, false).SetValue(s_step, 0));
    }

    internal static event Action<Player, BlockPos> Opening;

    internal static int StepOf(BlockState state) => state.GetValue(s_step);

    internal static BlockState WithStep(BlockState state, int step) => state.SetValue(s_step, step);

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.SequencerType.Instantiate();

    public override DirectionAxis GetRotationAxis(BlockState state)
    {
        return state.GetValue(s_vertical) ? DirectionAxis.Y : base.GetRotationAxis(state);
    }

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        Direction shaft = placer.IsSneaking() ? null : FindShaft(level, pos);
        DirectionAxis axis = (shaft ?? Direction.FromVec3(placer.GetViewVector(1.0f))).Axis;
        bool isVertical = axis == DirectionAxis.Y;
        return DefaultBlockState.SetValue(s_vertical, isVertical)
            .SetValue(Axis, isVertical ? placer.GetDirection().Axis : axis);
    }

    protected override BlockState FindTurned(Level level, BlockPos pos, BlockState state, Direction face)
    {
        if (face.Axis == DirectionAxis.Y)
            return base.FindTurned(level, pos, state, face);
        return state.GetValue(Axis) == face.Axis
            ? state
            : state.SetValue(s_vertical, !state.GetValue(s_vertical));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (!level.IsClientSide && !level.IsBlockToBeTickedAt(pos, this))
            level.AddToTickNextTick(pos, this, 1);
    }

    public override void Tick(Level level, BlockPos pos, BlockState state, Random random)
    {
        if (level.GetBlockEntity(pos) is SequencedGearshiftBlockEntity entity)
            entity.OnSignal(level.HasNeighborSignal(pos), StepOf(state) != 0);
    }

    public override bool TestUse(Level level, BlockPos pos, BlockState state, Player player) => true;

    public override bool Use(Level level, BlockPos pos, BlockState state, Player player, InteractionHand hand,
        Direction direction, float hitX, float hitY, float hitZ, bool clientSide)
    {
        if (!OpensFor(player, state, direction))
            return false;
        if (level.IsClientSide)
            Opening?.Invoke(player, pos);
        return true;
    }

    internal bool OpensFor(Player player, BlockState state, Direction side)
    {
        Item held = player.GetMainHandItem().GetItem();
        return player.Abilities.MayBuild && held is not WrenchItem &&
               (held is not KineticItem || !HasShaftTowards(state, side));
    }

    public override bool HasAnalogOutputSignal(BlockState state) => true;

    public override int GetAnalogOutputSignal(BlockState state, Level level, BlockPos pos) => StepOf(state);

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, s_vertical, s_step }, 3);
    }
}
