using System;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Redstone.Diodes;

public sealed class PulseBlock : GateBlock, IEntityBlock
{
    private readonly Func<BlockEntity> _create;

    public PulseBlock(Func<BlockEntity> create) : base(Inverted)
    {
        _create = create;
        BlockEntity = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Inverted, false));
    }

    private static AbstractProperty<bool> Inverted { get; } =
        (AbstractProperty<bool>)BooleanProperty.Create("inverted");

    protected override int Delay => 2;

    protected override AbstractProperty<bool> Switch => Inverted;

    public BlockEntity NewBlockEntity(Level level, int data) => _create();

    public override void OnRemove(Level level, BlockPos pos, BlockState state)
    {
        base.OnRemove(level, pos, state);
        level.RemoveBlockEntity(pos);
    }

    internal void SetPowering(Level level, BlockPos pos, BlockState state, bool isPowering)
    {
        if (!level.IsClientSide && IsPowering(state) != isPowering)
            Change(level, pos, state.SetValue(Powering, isPowering));
    }

    internal static bool IsInverted(BlockState state) => state.GetValue(Inverted);

    internal void SetInverted(Level level, BlockPos pos, BlockState state, bool isInverted)
    {
        if (IsInverted(state) != isInverted)
            Change(level, pos, state.SetValue(Inverted, isInverted));
    }

    protected override bool IsOn(BlockState state) => IsPowering(state) ^ state.GetValue(Inverted);
}
