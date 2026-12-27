using ArcCreate.Kinetics;
using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Entities;
using ConsolesForever.Levels;

namespace ArcCreate.Relays;

public sealed class SplitShaftBlock : AxisKineticBlock
{
    internal const float Reversed = -1.0f;
    internal const float Released = 0.0f;

    private readonly float _poweredRatio;

    public SplitShaftBlock(float poweredRatio) : base(Material.Stone)
    {
        _poweredRatio = poweredRatio;
        StoresAllStates = true;
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    internal static BooleanProperty Powered { get; } = new("powered");

    internal float GetOutputRatio(BlockState state) => state.GetValue(Powered) ? _poweredRatio : 1.0f;

    public override BlockRenderShape GetRenderShape(BlockState state) => BlockRenderShape.Model;

    public override bool HasShaftTowards(BlockState state, Direction face) => face.Axis == state.GetValue(Axis);

    public override BlockEntity NewBlockEntity(Level level, int data) => CreateRotation.SplitShaftType.Instantiate();

    public override BlockState GetStateForPlacement(Level level, BlockPos pos, Direction direction, float hitX,
        float hitY, float hitZ, int auxValue, LivingEntity placer)
    {
        return base.GetStateForPlacement(level, pos, direction, hitX, hitY, hitZ, auxValue, placer)
            .SetValue(Powered, level.HasNeighborSignal(pos));
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        if (level.IsClientSide || state.GetValue(Powered) == level.HasNeighborSignal(pos))
            return;
        if (level.GetBlockEntity(pos) is SplitShaftBlockEntity entity)
            entity.Switch(state.SetValue(Powered, !state.GetValue(Powered)));
    }

    public override int ConvertBlockStateToLegacyData(BlockState state) => 0;

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, Powered }, 2);
    }
}
