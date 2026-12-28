using ConsolesForever.Blocks;
using ConsolesForever.Blocks.BlockEntities;
using ConsolesForever.Blocks.States;
using ConsolesForever.Core;
using ConsolesForever.Levels;

namespace ArcCreate.Relays;

public sealed class ChainGearshiftBlock : ChainDriveBlock
{
    public ChainGearshiftBlock()
    {
        RegisterDefaultState(DefaultBlockState.SetValue(Powered, false));
    }

    private static BooleanProperty Powered => SplitShaftBlock.Powered;

    public override BlockEntity NewBlockEntity(Level level, int data)
    {
        return CreateRotation.ChainGearshiftType.Instantiate();
    }

    public override void NeighborChanged(BlockState state, Level level, BlockPos pos, Block block, BlockPos fromPos)
    {
        base.NeighborChanged(state, level, pos, block, fromPos);
        if (level.IsClientSide)
            return;
        (level.GetBlockEntity(pos) as ChainGearshiftBlockEntity)?.CheckSignal();
        BlockState joined = level.GetBlockState(pos);
        if (joined.GetBlock() == this && joined.GetValue(Powered) != level.HasNeighborSignal(pos))
            level.SetBlock(pos, joined.SetValue(Powered, !joined.GetValue(Powered)), UpdateClients, false);
    }

    public override BlockStateDefinition CreateBlockStateDefinition()
    {
        return new BlockStateDefinition(this, new Property[] { Axis, Part, AlongFirst, Powered }, 4);
    }

    protected override BlockState FindJoined(Level level, BlockPos pos, DirectionAxis axis)
    {
        return base.FindJoined(level, pos, axis).SetValue(Powered, level.HasNeighborSignal(pos));
    }
}
